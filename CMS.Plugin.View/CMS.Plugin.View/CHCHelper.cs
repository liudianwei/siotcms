using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO.Pipelines;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NVRCsharpDemo;

namespace CMS.Plugin.View;

public static class CHCHelper
{
	public readonly record struct PlaybackExceptionInfo(uint ExceptionType, int ErrorCode, DateTime OccurredAtUtc);

	public readonly record struct AlarmMessage
	{
		public int Command { get; }

		public CHCNetSDK.NET_DVR_ALARMER Message { get; }

		public byte[] Data { get; }

		public uint BufferLength { get; }

		public IntPtr User { get; }

		public unsafe AlarmMessage(int command, CHCNetSDK.NET_DVR_ALARMER message, nint alarmInfo, uint bufferLength, nint user)
		{
			Command = command;
			Message = message;
			Data = new byte[bufferLength];
			new Span<byte>((void*)alarmInfo, (int)bufferLength).CopyTo(Data);
			BufferLength = bufferLength;
			User = user;
		}

		public unsafe T CastTo<T>() where T : struct
		{
			fixed (byte* data = Data)
			{
				void* ptr = data;
				return (T)Marshal.PtrToStructure((IntPtr)ptr, typeof(T));
			}
		}
	}

	public class AlarmInfo
	{
		public List<ChannelWriter<AlarmMessage>> MessageWriters { get; }

		public AlarmInfo()
		{
			MessageWriters = new List<ChannelWriter<AlarmMessage>>();
		}

		public void Add(ChannelWriter<AlarmMessage> writer)
		{
			MessageWriters.Add(writer);
		}

		public void Raise(AlarmMessage message)
		{
			foreach (ChannelWriter<AlarmMessage> messageWriter in MessageWriters)
			{
				ValueTask valueTask = messageWriter.WriteAsync(message);
				if (!valueTask.IsCompleted)
				{
					valueTask.AsTask().GetAwaiter().GetResult();
				}
			}
		}
	}

	public class WriterInfo
	{
		private Action? firstWrited;

		public PipeWriter Writer { get; }

		public Action? FirstWrited => firstWrited;

		public ILogger Logger { get; }

		public TaskCompletionSource Source { get; }

		public WriterInfo(PipeWriter writer, ILogger logger)
			: this(null, writer, logger)
		{
		}

		public WriterInfo(Action firstWrited, PipeWriter writer, ILogger logger)
		{
			this.firstWrited = firstWrited;
			Writer = writer;
			Source = new TaskCompletionSource();
			Logger = logger;
		}

		public void SetNullFirstWrited()
		{
			firstWrited = null;
		}
	}

	private sealed class PlaybackCallbackState
	{
		private long lastPlaybackTimeTicks;

		public WriterInfo Writer { get; }

		public PlaybackCallbackState(WriterInfo writer)
		{
			Writer = writer;
		}

		public void UpdatePlaybackTime(DateTime playbackTime)
		{
			Interlocked.Exchange(ref lastPlaybackTimeTicks, playbackTime.Ticks);
		}

		public bool TryGetPlaybackTime(out DateTime playbackTime)
		{
			long num = Interlocked.Read(ref lastPlaybackTimeTicks);
			if (num <= 0)
			{
				playbackTime = default;
				return false;
			}
			playbackTime = new DateTime(num);
			return true;
		}
	}

	public class ChannelInfo
	{
		public int ChannelCount { get; set; }

		public int StartChannelId { get; set; }

		public List<ChannelItem>? Items { get; set; }

		public List<DChannelItem>? DItems { get; set; }
	}

	public class DChannelItem
	{
		public int No { get; set; }

		public string? Name { get; set; }

		public bool Online { get; set; }

		public bool Idle { get; set; }

		public byte StreamType { get; set; }

		public string? Ip { get; set; }

		public int IpChannel { get; set; }
	}

	public class ChannelItem
	{
		public int Id { get; set; }

		public bool Enable { get; set; }
	}

	public class VideoSearchResult
	{
		public string? FileName { get; set; }

		public DateTime StartTime { get; set; }

		public DateTime EndTime { get; set; }

		public int TotalSecond => (int)(EndTime - StartTime).TotalSeconds;
	}

	private static readonly CHCNetSDK.PLAYDATACALLBACK callback;

	private static readonly CHCNetSDK.PLAYESCALLBACK playbackEsCallback;

	private static CHCNetSDK.SETREALDATACALLBACK realtimeCallback;

	private static readonly CHCNetSDK.EXCEPYIONCALLBACK exceptionCallback;

	private static CHCNetSDK.MSGCallBack_V31 messageCallback;

	private static readonly object alarmLocker;

	private static ConcurrentDictionary<int, WriterInfo> RealDataCallbacks;

	private static ConcurrentDictionary<int, PlaybackCallbackState> PlaybackCallbacks;

	private static ConcurrentDictionary<int, PlaybackExceptionInfo> PlaybackExceptions;

	private static Dictionary<string, AlarmInfo> AlarmCallback;

	private static readonly Encoding gb2312;

	static CHCHelper()
	{
		alarmLocker = new object();
		RealDataCallbacks = new ConcurrentDictionary<int, WriterInfo>();
		PlaybackCallbacks = new ConcurrentDictionary<int, PlaybackCallbackState>();
		PlaybackExceptions = new ConcurrentDictionary<int, PlaybackExceptionInfo>();
		AlarmCallback = new Dictionary<string, AlarmInfo>();
		gb2312 = Encoding.GetEncoding("gb2312");
		if (!CHCNetSDK.NET_DVR_Init())
		{
			Console.WriteLine($"CHC DVR init fail {CHCNetSDK.NET_DVR_GetLastError()}");
		}
		callback = PlaybackCallback;
		playbackEsCallback = PlaybackEsCallback;
		realtimeCallback = RealDataCallBack;
		exceptionCallback = ExceptionCallback;
		messageCallback = MsgCallback;
		CHCNetSDK.NET_DVR_SetExceptionCallBack_V30(0u, IntPtr.Zero, exceptionCallback, IntPtr.Zero);
		CHCNetSDK.NET_DVR_SetDVRMessageCallBack_V31(messageCallback, IntPtr.Zero);
		CHCNetSDK.NET_DVR_LOCAL_GENERAL_CFG structure = new CHCNetSDK.NET_DVR_LOCAL_GENERAL_CFG
		{
			byAlarmJsonPictureSeparate = 1
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
		try
		{
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			CHCNetSDK.NET_DVR_SetSDKLocalCfg(17, intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static bool StopAlarm(int handle)
	{
		if (!CHCNetSDK.NET_DVR_CloseAlarmChan_V30(handle))
		{
			throw new Exception("Stop alarm failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
		}
		return false;
	}

	public static void StartAlarmCallback(string ip, ChannelWriter<AlarmMessage> writer)
	{
		lock (alarmLocker)
		{
			if (!AlarmCallback.TryGetValue(ip, out AlarmInfo value))
			{
				value = new AlarmInfo();
				AlarmCallback[ip] = value;
			}
			value.Add(writer);
		}
	}

	public static void StopAlarmCallback(string ip, ChannelWriter<AlarmMessage> writer)
	{
		lock (alarmLocker)
		{
			if (AlarmCallback.TryGetValue(ip, out AlarmInfo value))
			{
				value.MessageWriters.Remove(writer);
				if (value.MessageWriters.Count == 0)
				{
					AlarmCallback.Remove(ip);
				}
			}
		}
	}

	public static int BeginAlarm(int userId, byte level = 1)
	{
		CHCNetSDK.NET_DVR_SETUPALARM_PARAM lpSetupParam = default;
		lpSetupParam.dwSize = (uint)Marshal.SizeOf(lpSetupParam);
		lpSetupParam.byLevel = level;
		lpSetupParam.byAlarmInfoType = 1;
		lpSetupParam.byFaceAlarmDetection = 1;
		int num = CHCNetSDK.NET_DVR_SetupAlarmChan_V41(userId, ref lpSetupParam);
		if (num < 0)
		{
			throw new Exception("Begin alarm failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
		}
		return num;
	}

	private static bool MsgCallback(int lCommand, ref CHCNetSDK.NET_DVR_ALARMER pAlarmer, IntPtr pAlarmInfo, uint dwBufLen, IntPtr pUser)
	{
		lock (alarmLocker)
		{
			if (pAlarmer.byUserIDValid == 1)
			{
				string key = Encoding.UTF8.GetString(pAlarmer.sDeviceIP).Trim('\0');
				if (AlarmCallback.TryGetValue(key, out AlarmInfo value))
				{
					value.Raise(new AlarmMessage(lCommand, pAlarmer, pAlarmInfo, dwBufLen, pUser));
				}
			}
		}
		return true;
	}

	private static void ExceptionCallback(uint dwType, int lUserID, int lHandle, IntPtr pUser)
	{
		if (dwType == 32784 && lHandle >= 0)
		{
			PlaybackExceptions[lHandle] = new PlaybackExceptionInfo(dwType, (int)CHCNetSDK.NET_DVR_GetLastError(), DateTime.UtcNow);
		}
	}

	public static bool TryGetPlayBackException(int handle, out PlaybackExceptionInfo exceptionInfo)
	{
		return PlaybackExceptions.TryGetValue(handle, out exceptionInfo);
	}

	public static void ClearPlayBackException(int handle)
	{
		PlaybackExceptions.TryRemove(handle, out var _);
	}

	public static int InitDvrCallback(int userId, int channel, out int streamId, Config<CHCNetSDK.NET_DVR_PREVIEWINFO>? info = null)
	{
		CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO
		{
			lChannel = channel,
			dwStreamType = 0u,
			dwLinkMode = 0u,
			bBlocked = true,
			dwDisplayBufNum = 1u,
			byProtoType = 0,
			byPreviewMode = 0
		};
		info?.Invoke(ref lpPreviewInfo);
		streamId = CHCNetSDK.NET_DVR_RealPlay_V40(userId, ref lpPreviewInfo, null, (IntPtr)0);
		if (streamId < 0)
		{
			return (int)CHCNetSDK.NET_DVR_GetLastError();
		}
		return 0;
	}

	public static bool StopRealPlay(int callbackId, int handle)
	{
		RealDataCallbacks.TryRemove(callbackId, out WriterInfo _);
		return CHCNetSDK.NET_DVR_StopRealPlay(handle);
	}

	public static void RemoveRealDataCallBack(int callbackId)
	{
		RealDataCallbacks.TryRemove(callbackId, out WriterInfo _);
	}

	public static void SetRealDataCallBackWriter(int callbackId, WriterInfo info)
	{
		RealDataCallbacks.AddOrUpdate(callbackId, info, (int _, WriterInfo __) => info);
	}

	public static bool StartRealDataCallBack(int callbackId, int streamId, WriterInfo info)
	{
		SetRealDataCallBackWriter(callbackId, info);
		return CHCNetSDK.NET_DVR_SetRealDataCallBack(streamId, realtimeCallback, (uint)callbackId);
	}

	private unsafe static void RealDataCallBack(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, uint dwUser)
	{
		WriterInfo value = null;
		try
		{
			if (RealDataCallbacks.TryGetValue((int)dwUser, out value))
			{
				value.Writer.Write(new ReadOnlySpan<byte>((void*)pBuffer, (int)dwBufSize));
				ValueTask<FlushResult> valueTask = value.Writer.FlushAsync();
				if (!valueTask.IsCompleted)
				{
					valueTask.AsTask().GetAwaiter().GetResult();
				}
				else
				{
					valueTask.GetAwaiter().GetResult();
				}
				value.FirstWrited?.Invoke();
				value.SetNullFirstWrited();
			}
		}
		catch (Exception exception)
		{
			value?.Logger.LogError(exception, "Fail real userid:{uid},handler:{handler}", dwUser, lRealHandle);
		}
	}

	public static bool FreePlayBack(int userId, int handle)
	{
		RemovePlaybackCallback(handle);
		PlaybackExceptions.TryRemove(handle, out var _);
		return CHCNetSDK.NET_DVR_StopPlayBack(handle);
	}

	public static void RemovePlaybackCallback(int handle)
	{
		PlaybackCallbacks.TryRemove(handle, out PlaybackCallbackState _);
	}

	public static uint KeepPlayBackAlive(int handle)
	{
		uint LPOutValue = 0u;
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 25u, IntPtr.Zero, 0u, IntPtr.Zero, ref LPOutValue))
		{
			return CHCNetSDK.NET_DVR_GetLastError();
		}
		return 0u;
	}

	public static uint PausePlayBack(int handle)
	{
		uint LPOutValue = 0u;
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 3u, IntPtr.Zero, 0u, IntPtr.Zero, ref LPOutValue))
		{
			return CHCNetSDK.NET_DVR_GetLastError();
		}
		return 0u;
	}

	public static uint ResumePlayBack(int handle)
	{
		uint LPOutValue = 0u;
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 4u, IntPtr.Zero, 0u, IntPtr.Zero, ref LPOutValue))
		{
			return CHCNetSDK.NET_DVR_GetLastError();
		}
		return 0u;
	}

	public unsafe static bool TrySetPlayBackSpeedKbps(int handle, uint speedKbps, out uint errorCode)
	{
		uint LPOutValue = 0u;
		int num = checked((int)speedKbps);
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 24u, (IntPtr)(&num), 4u, IntPtr.Zero, ref LPOutValue))
		{
			errorCode = CHCNetSDK.NET_DVR_GetLastError();
			return false;
		}
		errorCode = 0u;
		return true;
	}

	public static int CreatePlayBackByTimeHandle(int userId, uint channel, DateTime? startTime, DateTime? endTime)
	{
		CHCNetSDK.NET_DVR_VOD_PARA pVodPara = default;
		pVodPara.dwSize = (uint)Marshal.SizeOf(pVodPara);
		pVodPara.struIDInfo.dwChannel = channel;
		if (startTime.HasValue)
		{
			pVodPara.struBeginTime.dwYear = startTime.Value.Year;
			pVodPara.struBeginTime.dwMonth = startTime.Value.Month;
			pVodPara.struBeginTime.dwDay = startTime.Value.Day;
			pVodPara.struBeginTime.dwHour = startTime.Value.Hour;
			pVodPara.struBeginTime.dwMinute = startTime.Value.Minute;
			pVodPara.struBeginTime.dwSecond = startTime.Value.Second;
		}
		if (endTime.HasValue)
		{
			pVodPara.struEndTime.dwYear = endTime.Value.Year;
			pVodPara.struEndTime.dwMonth = endTime.Value.Month;
			pVodPara.struEndTime.dwDay = endTime.Value.Day;
			pVodPara.struEndTime.dwHour = endTime.Value.Hour;
			pVodPara.struEndTime.dwMinute = endTime.Value.Minute;
			pVodPara.struEndTime.dwSecond = endTime.Value.Second;
		}
		int num = CHCNetSDK.NET_DVR_PlayBackByTime_V40(userId, ref pVodPara);
		if (num < 0)
		{
			throw new Exception("NET_DVR_PlayBackByTime_V40 failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
		}
		ClearPlayBackException(num);
		return num;
	}

	public static void StartPlayBack(int handle)
	{
		uint LPOutValue = 0u;
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 1u, IntPtr.Zero, 0u, IntPtr.Zero, ref LPOutValue))
		{
			throw new Exception("NET_DVR_PLAYSTART failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
		}
	}

	public unsafe static uint TryGetPlayBackPos(int handle, out int pos)
	{
		pos = 0;
		uint LPOutValue = 0u;
		byte* ptr = stackalloc byte[4];
		if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(handle, 13u, IntPtr.Zero, 0u, (IntPtr)ptr, ref LPOutValue))
		{
			return CHCNetSDK.NET_DVR_GetLastError();
		}
		if (LPOutValue < 4)
		{
			return 1u;
		}
		pos = *(int*)ptr;
		return 0u;
	}

	public static uint SerachByTime(int userId, int channelId, DateTime startTime, DateTime endTime, out List<VideoSearchResult> results)
	{
		CHCNetSDK.NET_DVR_FILECOND_V40 pFindCond = new CHCNetSDK.NET_DVR_FILECOND_V40
		{
			lChannel = channelId,
			dwFileType = 255u,
			dwIsLocked = 255u,
			struStartTime = 
			{
				dwYear = startTime.Year,
				dwMonth = startTime.Month,
				dwDay = startTime.Day,
				dwHour = startTime.Hour,
				dwMinute = startTime.Minute,
				dwSecond = startTime.Second
			},
			struStopTime = 
			{
				dwYear = endTime.Year,
				dwMonth = endTime.Month,
				dwDay = endTime.Day,
				dwHour = endTime.Hour,
				dwMinute = endTime.Minute,
				dwSecond = endTime.Second
			}
		};
		int num = CHCNetSDK.NET_DVR_FindFile_V40(userId, ref pFindCond);
		if (num < 0)
		{
			results = new List<VideoSearchResult>(0);
			return CHCNetSDK.NET_DVR_GetLastError();
		}
		CHCNetSDK.NET_DVR_FINDDATA_V30 lpFindData = default;
		results = new List<VideoSearchResult>();
		while (true)
		{
			int num2 = CHCNetSDK.NET_DVR_FindNextFile_V30(num, ref lpFindData);
			if (num2 != 1002)
			{
				switch (num2)
				{
				case 1000:
					goto IL_0154;
				default:
					_ = 1003;
					break;
				case 1001:
					break;
				}
				break;
			}
			continue;
			IL_0154:
			results.Add(new VideoSearchResult
			{
				FileName = lpFindData.sFileName,
				StartTime = new DateTime(lpFindData.struStartTime.dwYear, lpFindData.struStartTime.dwMonth, lpFindData.struStartTime.dwDay, lpFindData.struStartTime.dwHour, lpFindData.struStartTime.dwMinute, lpFindData.struStartTime.dwSecond),
				EndTime = new DateTime(lpFindData.struStopTime.dwYear, lpFindData.struStopTime.dwMonth, lpFindData.struStopTime.dwDay, lpFindData.struStopTime.dwHour, lpFindData.struStopTime.dwMinute, lpFindData.struStopTime.dwSecond)
			});
		}
		return 0u;
	}

	public static bool StartPlaybackCallback(int handle, WriterInfo writer)
	{
		PlaybackCallbacks[handle] = new PlaybackCallbackState(writer);
		PlaybackCallbackState value;
		if (!CHCNetSDK.NET_DVR_SetPlayDataCallBack(handle, callback, (uint)handle))
		{
			PlaybackCallbacks.TryRemove(handle, out value);
			return false;
		}
		if (!CHCNetSDK.NET_DVR_SetPlayBackESCallBack(handle, playbackEsCallback, IntPtr.Zero))
		{
			PlaybackCallbacks.TryRemove(handle, out value);
			return false;
		}
		return true;
	}

	private unsafe static void PlaybackCallback(int lPlayHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, uint dwUser)
	{
		PlaybackCallbackState value = null;
		try
		{
			if (PlaybackCallbacks.TryGetValue(lPlayHandle, out value))
			{
				value.Writer.Writer.Write(new ReadOnlySpan<byte>((void*)pBuffer, (int)dwBufSize));
				ValueTask<FlushResult> valueTask = value.Writer.Writer.FlushAsync();
				if (!valueTask.IsCompleted)
				{
					valueTask.AsTask().GetAwaiter().GetResult();
				}
				else
				{
					valueTask.GetAwaiter().GetResult();
				}
			}
		}
		catch (Exception exception)
		{
			value?.Writer.Logger.LogError(exception, "Fail playback handle:{handler}", lPlayHandle);
		}
	}

	private static void PlaybackEsCallback(int lPlayHandle, IntPtr pPackInfo, IntPtr pUser)
	{
		try
		{
			if (!(pPackInfo == IntPtr.Zero) && PlaybackCallbacks.TryGetValue(lPlayHandle, out PlaybackCallbackState value) && TryConvertPacketTime(Marshal.PtrToStructure<CHCNetSDK.NET_DVR_PACKET_INFO_EX>(pPackInfo), out var playbackTime))
			{
				value.UpdatePlaybackTime(playbackTime);
			}
		}
		catch
		{
		}
	}

	public static bool TryGetPlaybackFrameTime(int handle, out DateTime playbackTime)
	{
		playbackTime = default;
		if (PlaybackCallbacks.TryGetValue(handle, out PlaybackCallbackState value))
		{
			return value.TryGetPlaybackTime(out playbackTime);
		}
		return false;
	}

	private static bool TryConvertPacketTime(in CHCNetSDK.NET_DVR_PACKET_INFO_EX packetInfo, out DateTime playbackTime)
	{
		playbackTime = default;
		if (packetInfo.dwYear == 0 || packetInfo.dwMonth == 0 || packetInfo.dwDay == 0)
		{
			return false;
		}
		try
		{
			playbackTime = new DateTime((int)packetInfo.dwYear, (int)packetInfo.dwMonth, (int)packetInfo.dwDay, (int)packetInfo.dwHour, (int)packetInfo.dwMinute, (int)packetInfo.dwSecond).AddTicks((long)packetInfo.dwMillisecond * 10000L);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static int Login(string userName, out int userId, out CHCNetSDK.NET_DVR_DEVICEINFO_V30 dvrInfo, string pwd, string ip, ushort port = 8000)
	{
		dvrInfo = default;
		userId = CHCNetSDK.NET_DVR_Login_V30(ip, port, userName, pwd, ref dvrInfo);
		if (userId < 0)
		{
			return (int)CHCNetSDK.NET_DVR_GetLastError();
		}
		return 0;
	}

	public unsafe static ChannelInfo GetChannelInfo(int userId, CHCNetSDK.NET_DVR_DEVICEINFO_V30 dvrInfo, out CHCNetSDK.NET_DVR_IPPARACFG_V40 struIpParaCfgV40)
	{
		struIpParaCfgV40 = default;
		int num = Marshal.SizeOf(struIpParaCfgV40);
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			Marshal.StructureToPtr(struIpParaCfgV40, intPtr, fDeleteOld: false);
			uint lpBytesReturned = 0u;
			int num2 = 0;
			if (!CHCNetSDK.NET_DVR_GetDVRConfig(userId, 1062u, num2, intPtr, (uint)num, ref lpBytesReturned))
			{
				uint num3 = CHCNetSDK.NET_DVR_GetLastError();
				if (num3 == 23)
				{
					throw new Exception("当前设备没有通道");
				}
				throw new Exception("NET_DVR_GET_IPPARACFG_V40 failed, error code= " + num3);
			}
			struIpParaCfgV40 = (CHCNetSDK.NET_DVR_IPPARACFG_V40)Marshal.PtrToStructure(intPtr, typeof(CHCNetSDK.NET_DVR_IPPARACFG_V40));
			List<ChannelItem> list = new List<ChannelItem>();
			List<DChannelItem> list2 = new List<DChannelItem>();
			ChannelInfo result = new ChannelInfo
			{
				ChannelCount = dvrInfo.byChanNum,
				StartChannelId = dvrInfo.byStartChan,
				Items = list,
				DItems = list2
			};
			for (int i = 0; i < dvrInfo.byChanNum; i++)
			{
				list.Add(new ChannelItem
				{
					Id = i + dvrInfo.byStartChan,
					Enable = (struIpParaCfgV40.byAnalogChanEnable[i] != 0)
				});
			}
			int num4 = dvrInfo.byIPChanNum + 256 * dvrInfo.byHighDChanNum;
			new List<int>();
			for (int j = 0; j < num4; j++)
			{
				byte byGetStreamType = struIpParaCfgV40.struStreamMode[j].byGetStreamType;
				CHCNetSDK.NET_DVR_GET_STREAM_UNION uGetStream = struIpParaCfgV40.struStreamMode[j].uGetStream;
				if (byGetStreamType != 0)
				{
					continue;
				}
				num = Marshal.SizeOf(uGetStream);
				IntPtr intPtr2 = Marshal.AllocHGlobal(num);
				try
				{
					Marshal.StructureToPtr(uGetStream, intPtr2, fDeleteOld: false);
					CHCNetSDK.NET_DVR_IPCHANINFO nET_DVR_IPCHANINFO = (CHCNetSDK.NET_DVR_IPCHANINFO)Marshal.PtrToStructure(intPtr2, typeof(CHCNetSDK.NET_DVR_IPCHANINFO));
					int num5 = nET_DVR_IPCHANINFO.byIPID + nET_DVR_IPCHANINFO.byIPIDHigh * 256 - num2 * 64 - 1;
					string ip = null;
					if (num5 != -1)
					{
						fixed (byte* sIpV = struIpParaCfgV40.struIPDevInfo[num5].struIP.sIpV4)
						{
							ip = Marshal.PtrToStringUTF8((nint)sIpV);
						}
					}
					uint lpBytesReturned2 = 0u;
					string name = null;
					CHCNetSDK.NET_DVR_PICCFG_V30 structure = default;
					IntPtr intPtr3 = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
					try
					{
						Marshal.StructureToPtr(structure, intPtr3, fDeleteOld: false);
						if (CHCNetSDK.NET_DVR_GetDVRConfig(userId, 1002u, j + (int)struIpParaCfgV40.dwStartDChan, intPtr3, (uint)Marshal.SizeOf(structure), ref lpBytesReturned2))
						{
							structure = (CHCNetSDK.NET_DVR_PICCFG_V30)Marshal.PtrToStructure(intPtr3, typeof(CHCNetSDK.NET_DVR_PICCFG_V30));
							name = gb2312.GetString(structure.sChanName).Trim('\0');
						}
					}
					finally
					{
						Marshal.FreeHGlobal(intPtr3);
					}
					list2.Add(new DChannelItem
					{
						No = j + (int)struIpParaCfgV40.dwStartDChan,
						Idle = (nET_DVR_IPCHANINFO.byIPID == 0),
						Name = name,
						Online = (nET_DVR_IPCHANINFO.byIPID != 0 && nET_DVR_IPCHANINFO.byEnable != 0),
						StreamType = byGetStreamType,
						Ip = ip,
						IpChannel = nET_DVR_IPCHANINFO.byChannel
					});
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr2);
				}
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public static void Logout(int userId)
	{
		if (!CHCNetSDK.NET_DVR_Logout(userId))
		{
			CHCNetSDK.NET_DVR_Logout_V30(userId);
		}
	}
}
