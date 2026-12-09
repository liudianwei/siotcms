using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NVRCsharpDemo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Plugin.View;

internal class ThermalImagingPeripheralProcesser : PeripheralProcesserBase
{
	public const string IgnoreImageKey = "ignoreimage";

	public const string DebugMsgKey = "debugmsg";

	private int userId;

	private int handler = -1;

	private CancellationTokenSource? tokenSource;

	private Task? task;

	private Channel<CHCHelper.AlarmMessage>? messageHandler;

	private readonly Dictionary<int, ThermalImagingPeripheralCapabilityAddition?> caps;

	private static readonly JavaScriptEncoder allEncoder = JavaScriptEncoder.Create(UnicodeRanges.All);

	private readonly CapabilityFire? moveFire;

	private readonly CapabilityFire? coverFire;

	private readonly CapabilityFire? videoInvalidFire;

	public ThermalImagingPeripheralParamters Paramters { get; }

	public bool IsIgnoreImage { get; set; }

	public ILogger Logger { get; }

	public ThermalImagingPeripheralProcesser(StartPeripheralContext context, ThermalImagingPeripheralParamters paramters)
		: base(context)
	{
		Paramters = paramters;
		Logger = context.Provider.GetRequiredService<ILogger<ThermalImagingPeripheralProcesser>>();
		caps = new Dictionary<int, ThermalImagingPeripheralCapabilityAddition>();
		foreach (PeripheralCapability capability in context.Capabilities)
		{
			caps[capability.Id] = ThermalImagingPeripheralCapabilityAddition.From(capability.Addition);
		}
	}

	protected override Task OnStartAsync(CancellationToken token = default(CancellationToken))
	{
		if (CHCHelper.Login(Paramters.UserName, out userId, out var _, Paramters.Password, Paramters.Ip, (ushort)Paramters.ServicePort) != 0)
		{
			throw new Exception("Login fail return " + userId);
		}
		messageHandler = Channel.CreateUnbounded<CHCHelper.AlarmMessage>();
		handler = CHCHelper.BeginAlarm(userId, 1);
		CHCHelper.StartAlarmCallback(Paramters.Ip, messageHandler.Writer);
		tokenSource = new CancellationTokenSource();
		task = Task.Factory.StartNew((Func<Task>)LoopSend, tokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
		return Task.CompletedTask;
	}

	protected override Task OnStopAsync(CancellationToken token = default(CancellationToken))
	{
		Close();
		return Task.CompletedTask;
	}

	private async Task LoopSend()
	{
		StartPeripheralContext ctx = Context;
		_ = Paramters;
		CancellationTokenSource ts = tokenSource;
		Channel<CHCHelper.AlarmMessage> channel = messageHandler;
		bool isIgnoreImage = true;
		while (!ts.IsCancellationRequested)
		{
			try
			{
				CHCHelper.AlarmMessage message = await channel.Reader.ReadAsync();
				using MemoryStream mem = new MemoryStream();
				using Utf8JsonWriter writer = new Utf8JsonWriter(mem, new JsonWriterOptions
				{
					Encoder = allEncoder,
					SkipValidation = true
				});
				writer.WriteStartObject();
				writer.WriteString("command", "0x" + message.Command.ToString("X"));
				Process(ref message, writer, isIgnoreImage, out string eventId, out int? channelId, out ThermalImagingPeripheralCapabilityAddition addition);
				writer.WriteEndObject();
				writer.Flush();
				byte[] data = mem.ToArray();
				channelId.ToString();
				PeripheralCapability cap = TryGetCapability();
				if (cap == null && channelId > 33)
				{
					channelId -= 33;
					channelId.ToString();
					cap = TryGetCapability();
				}
				await ctx.DataWriter.WriteAsync(new ByteArrayPeripheralData(data)
				{
					Peripheral = ctx.Peripheral,
					Capability = cap,
					ChannelId = channelId.ToString()
				});
				if (Logger.IsEnabled(LogLevel.Trace))
				{
					Logger.LogTrace("{peripheralid}({name}):{CapabilityId} --> {raw} !addition --> {} ", ctx.Peripheral.Id, ctx.Peripheral.Name, cap?.CapabilityId, Encoding.UTF8.GetString(data), addition?.ToJson());
				}
				PeripheralCapability? TryGetCapability()
				{
					return ctx.Capabilities.Where((PeripheralCapability x) => x.Listen).FirstOrDefault((PeripheralCapability x) => x.CapabilityId == eventId || (caps[x.Id]?.Equals(addition) ?? false));
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, "Fail to process hk");
				try
				{
					if (ctx.ExceptionWriter != null)
					{
						await ctx.ExceptionWriter.WriteAsync(ex);
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private unsafe void Process(ref CHCHelper.AlarmMessage message, Utf8JsonWriter writer, bool ignoreImage, out string? eventId, out int? channelId, out ThermalImagingPeripheralCapabilityAddition? addition)
	{
		eventId = null;
		channelId = null;
		addition = null;
		switch (message.Command)
		{
		case 4352:
		{
			CHCNetSDK.NET_DVR_ALARMINFO nET_DVR_ALARMINFO = message.CastTo<CHCNetSDK.NET_DVR_ALARMINFO>();
			writer.WriteNumber("type", nET_DVR_ALARMINFO.dwAlarmType);
			for (int j = 0; j < nET_DVR_ALARMINFO.dwAlarmRelateChannel.Length; j++)
			{
				if (nET_DVR_ALARMINFO.dwAlarmRelateChannel[j] == 1)
				{
					channelId = j + 1;
				}
			}
			writer.WriteString("channelId", channelId.ToString());
			writer.WriteNumber("type", nET_DVR_ALARMINFO.dwAlarmType);
			if (nET_DVR_ALARMINFO.dwAlarmType == 3)
			{
				moveFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.motionDetection.CapabilityId;
			}
			else if (nET_DVR_ALARMINFO.dwAlarmType == 6)
			{
				coverFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.shelteralarm.CapabilityId;
			}
			else if (nET_DVR_ALARMINFO.dwAlarmType == 2)
			{
				videoInvalidFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.tamperDetection.CapabilityId;
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.Basic,
				Code = message.Command,
				SubCode = nET_DVR_ALARMINFO.dwAlarmType.ToString()
			};
			break;
		}
		case 16384:
		{
			CHCNetSDK.NET_DVR_ALARMINFO_V30 nET_DVR_ALARMINFO_V = message.CastTo<CHCNetSDK.NET_DVR_ALARMINFO_V30>();
			for (int i = 0; i < nET_DVR_ALARMINFO_V.byChannel.Length; i++)
			{
				if (nET_DVR_ALARMINFO_V.byChannel[i] == 1)
				{
					channelId = i + 1;
				}
			}
			writer.WriteString("channelId", channelId.ToString());
			writer.WriteNumber("type", nET_DVR_ALARMINFO_V.dwAlarmType);
			if (nET_DVR_ALARMINFO_V.dwAlarmType == 3)
			{
				moveFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.motionDetection.CapabilityId;
			}
			else if (nET_DVR_ALARMINFO_V.dwAlarmType == 6)
			{
				coverFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.shelteralarm.CapabilityId;
			}
			else if (nET_DVR_ALARMINFO_V.dwAlarmType == 2)
			{
				videoInvalidFire?.SetRaise(raised: true);
				eventId = ThermalImagingPeripheralEventProvider.tamperDetection.CapabilityId;
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.Basic,
				Code = message.Command,
				SubCode = nET_DVR_ALARMINFO_V.dwAlarmType.ToString()
			};
			break;
		}
		case 4354:
		{
			CHCNetSDK.NET_VCA_RULE_ALARM nET_VCA_RULE_ALARM = message.CastTo<CHCNetSDK.NET_VCA_RULE_ALARM>();
			channelId = nET_VCA_RULE_ALARM.struDevInfo.byChannel;
			writer.WriteString("channelId", channelId.ToString());
			writer.WriteNumber("eventTypeEx", nET_VCA_RULE_ALARM.struRuleInfo.wEventTypeEx);
			if (!ignoreImage && nET_VCA_RULE_ALARM.dwPicDataLen != 0)
			{
				byte[] array7 = new byte[nET_VCA_RULE_ALARM.dwPicDataLen];
				new Span<byte>((void*)nET_VCA_RULE_ALARM.pImage, (int)nET_VCA_RULE_ALARM.dwPicDataLen).CopyTo(array7);
				writer.WriteBase64String("image", array7);
			}
			string text12 = ((nET_VCA_RULE_ALARM.dwAbsTime >> 26) + 2000).ToString();
			string text13 = ((nET_VCA_RULE_ALARM.dwAbsTime >> 22) & 0xF).ToString("d2");
			string text14 = ((nET_VCA_RULE_ALARM.dwAbsTime >> 17) & 0x1F).ToString("d2");
			string text15 = ((nET_VCA_RULE_ALARM.dwAbsTime >> 12) & 0x1F).ToString("d2");
			string text16 = ((nET_VCA_RULE_ALARM.dwAbsTime >> 6) & 0x3F).ToString("d2");
			string text17 = (nET_VCA_RULE_ALARM.dwAbsTime & 0x3F).ToString("d2");
			string value = text12 + "-" + text13 + "-" + text14 + " " + text15 + ":" + text16 + ":" + text17;
			writer.WriteString("time", value);
			uint cb = (uint)Marshal.SizeOf(nET_VCA_RULE_ALARM.struRuleInfo.uEventParam);
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition,
				Code = message.Command,
				SubCode = nET_VCA_RULE_ALARM.struRuleInfo.wEventTypeEx.ToString()
			};
			switch (nET_VCA_RULE_ALARM.struRuleInfo.wEventTypeEx)
			{
			case 1:
			{
				IntPtr intPtr4 = Marshal.AllocHGlobal((int)cb);
				try
				{
					Marshal.StructureToPtr(nET_VCA_RULE_ALARM.struRuleInfo.uEventParam, intPtr4, fDeleteOld: false);
					_ = (CHCNetSDK.NET_VCA_TRAVERSE_PLANE)Marshal.PtrToStructure(intPtr4, typeof(CHCNetSDK.NET_VCA_TRAVERSE_PLANE));
					_ = "穿越警戒面，目标ID：" + nET_VCA_RULE_ALARM.struTargetInfo.dwID;
					break;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr4);
				}
			}
			case 2:
			{
				IntPtr intPtr3 = Marshal.AllocHGlobal((int)cb);
				try
				{
					Marshal.StructureToPtr(nET_VCA_RULE_ALARM.struRuleInfo.uEventParam, intPtr3, fDeleteOld: false);
					_ = (CHCNetSDK.NET_VCA_AREA)Marshal.PtrToStructure(intPtr3, typeof(CHCNetSDK.NET_VCA_AREA));
					_ = "目标进入区域，目标ID：" + nET_VCA_RULE_ALARM.struTargetInfo.dwID;
					break;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr3);
				}
			}
			case 3:
			{
				IntPtr intPtr2 = Marshal.AllocHGlobal((int)cb);
				try
				{
					Marshal.StructureToPtr(nET_VCA_RULE_ALARM.struRuleInfo.uEventParam, intPtr2, fDeleteOld: false);
					_ = (CHCNetSDK.NET_VCA_AREA)Marshal.PtrToStructure(intPtr2, typeof(CHCNetSDK.NET_VCA_AREA));
					_ = "目标离开区域，目标ID：" + nET_VCA_RULE_ALARM.struTargetInfo.dwID;
					break;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr2);
				}
			}
			case 4:
			{
				IntPtr intPtr = Marshal.AllocHGlobal((int)cb);
				try
				{
					Marshal.StructureToPtr(nET_VCA_RULE_ALARM.struRuleInfo.uEventParam, intPtr, fDeleteOld: false);
					CHCNetSDK.NET_VCA_INTRUSION nET_VCA_INTRUSION = (CHCNetSDK.NET_VCA_INTRUSION)Marshal.PtrToStructure(intPtr, typeof(CHCNetSDK.NET_VCA_INTRUSION));
					int num = 0;
					string text18 = "";
					for (num = 0; num < nET_VCA_INTRUSION.struRegion.dwPointNum; num++)
					{
						text18 = text18 + "(" + nET_VCA_INTRUSION.struRegion.struPos[num].fX + "," + nET_VCA_INTRUSION.struRegion.struPos[num].fY + ")";
					}
					_ = "周界入侵，目标ID：" + nET_VCA_RULE_ALARM.struTargetInfo.dwID + "，区域范围：" + text18;
					break;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			default:
				_ = "其他异常行为识别报警，目标ID：" + nET_VCA_RULE_ALARM.struTargetInfo.dwID;
				break;
			}
			break;
		}
		case 10240:
			message.CastTo<CHCNetSDK.NET_DVR_PLATE_RESULT>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.TransportationProducts,
				Code = message.Command
			};
			break;
		case 12368:
			message.CastTo<CHCNetSDK.NET_ITS_PLATE_RESULT>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.TransportationProducts,
				Code = message.Command
			};
			break;
		case 12417:
			message.CastTo<CHCNetSDK.NET_DVR_TPS_REAL_TIME_INFO>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.TransportationProducts,
				Code = message.Command
			};
			break;
		case 12418:
			message.CastTo<CHCNetSDK.NET_DVR_TPS_STATISTICS_INFO>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.TransportationProducts,
				Code = message.Command
			};
			break;
		case 4355:
			message.CastTo<CHCNetSDK.NET_DVR_PDC_ALRAM_INFO>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications,
				Code = message.Command
			};
			break;
		case 18833:
		{
			CHCNetSDK.NET_DVR_FIREDETECTION_ALARM nET_DVR_FIREDETECTION_ALARM = message.CastTo<CHCNetSDK.NET_DVR_FIREDETECTION_ALARM>();
			channelId = nET_DVR_FIREDETECTION_ALARM.struDevInfo.byChannel;
			writer.WriteString("channelId", channelId.ToString());
			string text20 = ((nET_DVR_FIREDETECTION_ALARM.dwAbsTime >> 26) + 2000).ToString();
			string text21 = ((nET_DVR_FIREDETECTION_ALARM.dwAbsTime >> 22) & 0xF).ToString("d2");
			string text22 = ((nET_DVR_FIREDETECTION_ALARM.dwAbsTime >> 17) & 0x1F).ToString("d2");
			string text23 = ((nET_DVR_FIREDETECTION_ALARM.dwAbsTime >> 12) & 0x1F).ToString("d2");
			string text24 = ((nET_DVR_FIREDETECTION_ALARM.dwAbsTime >> 6) & 0x3F).ToString("d2");
			string text25 = (nET_DVR_FIREDETECTION_ALARM.dwAbsTime & 0x3F).ToString("d2");
			string text26 = text20 + "-" + text21 + "-" + text22 + " " + text23 + ":" + text24 + ":" + text25;
			writer.WriteString("time", text26);
			writer.WriteNumber("alarmSubType", nET_DVR_FIREDETECTION_ALARM.byAlarmSubType);
			writer.WriteNumber("strategyType", nET_DVR_FIREDETECTION_ALARM.byStrategyType);
			writer.WriteNumber("maximumTemperature", nET_DVR_FIREDETECTION_ALARM.wFireMaxTemperature);
			writer.WriteNumber("targetDistance", nET_DVR_FIREDETECTION_ALARM.wTargetDistance);
			writer.WriteString("ip", Encoding.UTF8.GetString(message.Message.sDeviceIP).TrimEnd('\0'));
			_ = "火点检测报警，触发时间：" + text26 + "，报警子类型：" + nET_DVR_FIREDETECTION_ALARM.byAlarmSubType + ",火点最高温度：" + nET_DVR_FIREDETECTION_ALARM.wFireMaxTemperature + ",火点目标距离：" + nET_DVR_FIREDETECTION_ALARM.wTargetDistance;
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.ThermalImaging,
				Code = message.Command
			};
			eventId = ThermalImagingPeripheralEventProvider.temperature.CapabilityId;
			break;
		}
		case 21010:
		{
			CHCNetSDK.NET_DVR_THERMOMETRY_ALARM nET_DVR_THERMOMETRY_ALARM = message.CastTo<CHCNetSDK.NET_DVR_THERMOMETRY_ALARM>();
			channelId = (int)nET_DVR_THERMOMETRY_ALARM.dwChannel;
			writer.WriteString("channelId", channelId.ToString());
			string text3 = ((nET_DVR_THERMOMETRY_ALARM.dwAbsTime >> 26) + 2000).ToString();
			string text4 = ((nET_DVR_THERMOMETRY_ALARM.dwAbsTime >> 22) & 0xF).ToString("d2");
			string text5 = ((nET_DVR_THERMOMETRY_ALARM.dwAbsTime >> 17) & 0x1F).ToString("d2");
			string text6 = ((nET_DVR_THERMOMETRY_ALARM.dwAbsTime >> 12) & 0x1F).ToString("d2");
			string text7 = ((nET_DVR_THERMOMETRY_ALARM.dwAbsTime >> 6) & 0x3F).ToString("d2");
			string text8 = (nET_DVR_THERMOMETRY_ALARM.dwAbsTime & 0x3F).ToString("d2");
			string text9 = text3 + "-" + text4 + "-" + text5 + " " + text6 + ":" + text7 + ":" + text8;
			writer.WriteString("time", text9);
			writer.WriteNumber("channel", nET_DVR_THERMOMETRY_ALARM.dwChannel);
			writer.WriteNumber("ruleId", nET_DVR_THERMOMETRY_ALARM.byRuleID);
			writer.WriteNumber("calibType", nET_DVR_THERMOMETRY_ALARM.byRuleCalibType);
			writer.WriteNumber("alarmType", nET_DVR_THERMOMETRY_ALARM.byAlarmType);
			writer.WriteNumber("alarmRule", nET_DVR_THERMOMETRY_ALARM.byAlarmRule);
			writer.WriteNumber("thermometryUnit", nET_DVR_THERMOMETRY_ALARM.byThermometryUnit);
			writer.WriteNumber("temperature", nET_DVR_THERMOMETRY_ALARM.fCurrTemperature);
			if (!ignoreImage && nET_DVR_THERMOMETRY_ALARM.dwPicLen != 0 && nET_DVR_THERMOMETRY_ALARM.pPicBuff != IntPtr.Zero)
			{
				byte[] array3 = new byte[nET_DVR_THERMOMETRY_ALARM.dwPicLen];
				new Span<byte>((void*)nET_DVR_THERMOMETRY_ALARM.pPicBuff, (int)nET_DVR_THERMOMETRY_ALARM.dwPicLen).CopyTo(array3);
				writer.WriteBase64String("pic", array3);
			}
			if (!ignoreImage && nET_DVR_THERMOMETRY_ALARM.dwThermalPicLen != 0 && nET_DVR_THERMOMETRY_ALARM.pThermalPicBuff != IntPtr.Zero)
			{
				byte[] array4 = new byte[nET_DVR_THERMOMETRY_ALARM.dwThermalPicLen];
				new Span<byte>((void*)nET_DVR_THERMOMETRY_ALARM.pThermalPicBuff, (int)nET_DVR_THERMOMETRY_ALARM.dwThermalPicLen).CopyTo(array4);
				writer.WriteBase64String("thermalPic", array4);
			}
			_ = "温度报警，触发时间：" + text9 + "，通道：" + nET_DVR_THERMOMETRY_ALARM.dwChannel + ", 规则ID：" + nET_DVR_THERMOMETRY_ALARM.byRuleID + ",规则标定类型：" + nET_DVR_THERMOMETRY_ALARM.byRuleCalibType + "，温度:" + nET_DVR_THERMOMETRY_ALARM.fCurrTemperature;
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.ThermalImaging,
				Code = message.Command
			};
			eventId = ThermalImagingPeripheralEventProvider.temperatureDetection.CapabilityId;
			break;
		}
		case 12374:
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.TransportationProducts,
				Code = message.Command
			};
			message.CastTo<CHCNetSDK.NET_ITS_PARK_VEHICLE>();
			break;
		case 20736:
			message.CastTo<CHCNetSDK.NET_DVR_DIAGNOSIS_UPLOAD>();
			break;
		case 4370:
			message.CastTo<CHCNetSDK.NET_VCA_FACESNAP_RESULT>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications,
				Code = message.Command
			};
			break;
		case 10498:
			message.CastTo<CHCNetSDK.NET_VCA_FACESNAP_MATCH_ALARM>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications,
				Code = message.Command
			};
			break;
		case 16400:
			message.CastTo<CHCNetSDK.NET_DVR_FACE_DETECTION>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AlarmProducts,
				Code = message.Command
			};
			break;
		case 4391:
			message.CastTo<CHCNetSDK.NET_DVR_CID_ALARM>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AlarmProducts,
				Code = message.Command
			};
			break;
		case 4402:
			message.CastTo<CHCNetSDK.NET_DVR_VIDEO_INTERCOM_EVENT>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.VideoIntercom,
				Code = message.Command
			};
			break;
		case 20482:
			message.CastTo<CHCNetSDK.NET_DVR_ACS_ALARM_INFO>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.VideoIntercom,
				Code = message.Command
			};
			break;
		case 20992:
			message.CastTo<CHCNetSDK.NET_DVR_ID_CARD_INFO_ALARM>();
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AlarmProducts,
				Code = message.Command
			};
			break;
		case 16417:
		{
			CHCNetSDK.NET_AIOP_VIDEO_HEAD nET_AIOP_VIDEO_HEAD = message.CastTo<CHCNetSDK.NET_AIOP_VIDEO_HEAD>();
			if (nET_AIOP_VIDEO_HEAD.dwAIOPDataSize != 0 && nET_AIOP_VIDEO_HEAD.pBufferAIOPData != IntPtr.Zero)
			{
				int dwAIOPDataSize4 = (int)nET_AIOP_VIDEO_HEAD.dwAIOPDataSize;
				byte[] array8 = new byte[dwAIOPDataSize4];
				Marshal.Copy(nET_AIOP_VIDEO_HEAD.pBufferAIOPData, array8, 0, dwAIOPDataSize4);
				string text19 = Encoding.UTF8.GetString(array8);
				try
				{
					JObject.Parse(text19);
					Logger.LogTrace($"[COMM_UPLOAD_AIOP_VIDEO][{message.Command}] ISAPI {text19}");
					writer.WritePropertyName("json");
					writer.WriteRawValue(text19);
				}
				catch (Newtonsoft.Json.JsonException exception5)
				{
					Logger.LogWarning("[COMM_UPLOAD_AIOP_VIDEO]Error to parse ISAPI ALARM json with {len} data", dwAIOPDataSize4);
					if (Logger.IsEnabled(LogLevel.Trace))
					{
						Logger.LogTrace(exception5, "[COMM_UPLOAD_AIOP_VIDEO]Data {data}", text19);
					}
				}
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AI,
				Code = message.Command
			};
			break;
		}
		case 16418:
		{
			CHCNetSDK.NET_AIOP_PICTURE_HEAD nET_AIOP_PICTURE_HEAD = message.CastTo<CHCNetSDK.NET_AIOP_PICTURE_HEAD>();
			if (nET_AIOP_PICTURE_HEAD.dwAIOPDataSize != 0 && nET_AIOP_PICTURE_HEAD.pBufferAIOPData != IntPtr.Zero)
			{
				int dwAIOPDataSize3 = (int)nET_AIOP_PICTURE_HEAD.dwAIOPDataSize;
				byte[] array6 = new byte[dwAIOPDataSize3];
				Marshal.Copy(nET_AIOP_PICTURE_HEAD.pBufferAIOPData, array6, 0, dwAIOPDataSize3);
				string text11 = Encoding.UTF8.GetString(array6);
				try
				{
					JObject.Parse(text11);
					Logger.LogTrace($"[COMM_UPLOAD_AIOP_PICTURE][{message.Command}] ISAPI {text11}");
					writer.WritePropertyName("json");
					writer.WriteRawValue(text11);
				}
				catch (Newtonsoft.Json.JsonException exception4)
				{
					Logger.LogWarning("[COMM_UPLOAD_AIOP_PICTURE]Error to parse ISAPI ALARM json with {len} data", dwAIOPDataSize3);
					if (Logger.IsEnabled(LogLevel.Trace))
					{
						Logger.LogTrace(exception4, "[COMM_UPLOAD_AIOP_PICTURE]Data {data}", text11);
					}
				}
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AI,
				Code = message.Command
			};
			break;
		}
		case 16419:
		{
			CHCNetSDK.NET_AIOP_POLLING_SNAP_HEAD nET_AIOP_POLLING_SNAP_HEAD2 = message.CastTo<CHCNetSDK.NET_AIOP_POLLING_SNAP_HEAD>();
			if (nET_AIOP_POLLING_SNAP_HEAD2.dwAIOPDataSize != 0 && nET_AIOP_POLLING_SNAP_HEAD2.pBufferAIOPData != IntPtr.Zero)
			{
				int dwAIOPDataSize2 = (int)nET_AIOP_POLLING_SNAP_HEAD2.dwAIOPDataSize;
				byte[] array5 = new byte[dwAIOPDataSize2];
				Marshal.Copy(nET_AIOP_POLLING_SNAP_HEAD2.pBufferAIOPData, array5, 0, dwAIOPDataSize2);
				string text10 = Encoding.UTF8.GetString(array5);
				try
				{
					JObject.Parse(text10);
					Logger.LogTrace($"[COMM_UPLOAD_AIOP_POLLING_SNAP][{message.Command}] ISAPI {text10}");
					writer.WritePropertyName("json");
					writer.WriteRawValue(text10);
				}
				catch (Newtonsoft.Json.JsonException exception3)
				{
					Logger.LogWarning("[COMM_UPLOAD_AIOP_POLLING_SNAP]Error to parse ISAPI ALARM json with {len} data", dwAIOPDataSize2);
					if (Logger.IsEnabled(LogLevel.Trace))
					{
						Logger.LogTrace(exception3, "[COMM_UPLOAD_AIOP_POLLING_SNAP]Data {data}", text10);
					}
				}
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AI,
				Code = message.Command
			};
			break;
		}
		case 16420:
		{
			CHCNetSDK.NET_AIOP_POLLING_SNAP_HEAD nET_AIOP_POLLING_SNAP_HEAD = message.CastTo<CHCNetSDK.NET_AIOP_POLLING_SNAP_HEAD>();
			if (nET_AIOP_POLLING_SNAP_HEAD.dwAIOPDataSize != 0 && nET_AIOP_POLLING_SNAP_HEAD.pBufferAIOPData != IntPtr.Zero)
			{
				int dwAIOPDataSize = (int)nET_AIOP_POLLING_SNAP_HEAD.dwAIOPDataSize;
				byte[] array2 = new byte[dwAIOPDataSize];
				Marshal.Copy(nET_AIOP_POLLING_SNAP_HEAD.pBufferAIOPData, array2, 0, dwAIOPDataSize);
				string text2 = Encoding.UTF8.GetString(array2);
				try
				{
					JObject.Parse(text2);
					Logger.LogTrace($"[COMM_UPLOAD_AIOP_POLLING_VIDEO][{message.Command}] ISAPI {text2}");
					writer.WritePropertyName("json");
					writer.WriteRawValue(text2);
				}
				catch (Newtonsoft.Json.JsonException exception2)
				{
					Logger.LogWarning("[COMM_UPLOAD_AIOP_POLLING_VIDEO]Error to parse ISAPI ALARM json with {len} data", dwAIOPDataSize);
					if (Logger.IsEnabled(LogLevel.Trace))
					{
						Logger.LogTrace(exception2, "[COMM_UPLOAD_AIOP_POLLING_VIDEO]Data {data}", text2);
					}
				}
			}
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AI,
				Code = message.Command
			};
			break;
		}
		case 24585:
		{
			CHCNetSDK.NET_DVR_ALARM_ISAPI_INFO nET_DVR_ALARM_ISAPI_INFO = message.CastTo<CHCNetSDK.NET_DVR_ALARM_ISAPI_INFO>();
			string subCode = null;
			if (nET_DVR_ALARM_ISAPI_INFO.dwAlarmDataLen != 0 && nET_DVR_ALARM_ISAPI_INFO.pAlarmData != IntPtr.Zero)
			{
				if (nET_DVR_ALARM_ISAPI_INFO.byDataType == 2)
				{
					int dwAlarmDataLen = (int)nET_DVR_ALARM_ISAPI_INFO.dwAlarmDataLen;
					byte[] array = new byte[dwAlarmDataLen];
					Marshal.Copy(nET_DVR_ALARM_ISAPI_INFO.pAlarmData, array, 0, dwAlarmDataLen);
					string text = Encoding.UTF8.GetString(array);
					try
					{
						JObject jObject = JObject.Parse(text);
						if (int.TryParse(jObject["channelID"]?.ToString(), out var result))
						{
							channelId = result;
						}
						subCode = jObject["eventType"]?.ToString();
						Logger.LogTrace($"[{message.Command}] ISAPI {text}");
						writer.WritePropertyName("json");
						writer.WriteRawValue(text);
					}
					catch (Newtonsoft.Json.JsonException exception)
					{
						Logger.LogWarning("[COMM_ISAPI_ALARM]Error to parse ISAPI ALARM json with {len} data", dwAlarmDataLen);
						if (Logger.IsEnabled(LogLevel.Trace))
						{
							Logger.LogTrace(exception, "[COMM_ISAPI_ALARM]Data {data}", text);
						}
					}
				}
				else
				{
					Logger.LogTrace("[COMM_ISAPI_ALARM]The hk {type} data is not support! length {len}, point {point}", nET_DVR_ALARM_ISAPI_INFO.byDataType, nET_DVR_ALARM_ISAPI_INFO.dwAlarmDataLen, nET_DVR_ALARM_ISAPI_INFO.pAlarmData);
				}
			}
			else
			{
				Logger.LogTrace("[COMM_ISAPI_ALARM]The hk data is empty!");
			}
			Logger.LogTrace("[COMM_ISAPI_ALARM]The ISAPI_ALARM complated!");
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.AI,
				Code = message.Command,
				SubCode = subCode
			};
			break;
		}
		case 21009:
			channelId = (int)message.CastTo<CHCNetSDK.NET_DVR_THERMOMETRY_ALARM>().dwChannel;
			writer.WriteString("channelId", channelId.ToString());
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.Basic,
				Code = message.Command
			};
			break;
		default:
			addition = new ThermalImagingPeripheralCapabilityAddition
			{
				Type = ThermalImagingPeripheralClassic.EventTypes.Basic,
				Code = message.Command
			};
			break;
		}
	}

	private void Close()
	{
		if (handler >= 0)
		{
			CHCHelper.StopAlarm(handler);
		}
		if (messageHandler != null)
		{
			CHCHelper.StopAlarmCallback(Paramters.Ip, messageHandler.Writer);
		}
		CHCHelper.Logout(userId);
		tokenSource?.Cancel();
	}

	protected override void OnDisposed()
	{
		Close();
	}
}
