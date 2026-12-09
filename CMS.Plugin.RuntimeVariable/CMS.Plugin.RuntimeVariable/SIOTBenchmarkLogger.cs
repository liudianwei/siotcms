using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue;
using Microsoft.Extensions.Logging;
using SecurityLogin;

namespace CMS.Plugin.RuntimeVariable;

public class SIOTBenchmarkLogger
{
	internal class DayLogItem : IDisposable
	{
		public readonly DateTime Time;

		private readonly List<LogItem> Items;

		private LogItem lastItem;

		private int currentFilePart;

		public string FileNamePrefx { get; }

		public int CurrentFilePart => Volatile.Read(ref currentFilePart);

		public string Folder { get; }

		public int MaxRow { get; }

		public long MaxSize { get; }

		public ComparessTypes ComparessType { get; }

		public DayLogItem(DateTime time, string folder, int maxRow, long maxSize, ComparessTypes comparessType)
		{
			Items = new List<LogItem>();
			Folder = folder;
			Time = time;
			FileNamePrefx = time.ToString("yyyyMMdd");
			ScanLog();
			MaxRow = maxRow;
			MaxSize = maxSize;
			ComparessType = comparessType;
		}

		public void Write(in SIOTBenchmarkItem item)
		{
			SwapFileIfNeed();
			lastItem.Write(in item);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SwapFileIfNeed()
		{
			if (lastItem == null || lastItem.Count >= MaxRow || lastItem.Size >= MaxSize)
			{
				SwapFile();
			}
		}

		private void SwapFile()
		{
			lastItem?.Close();
			string fileName = GetFileName(currentFilePart);
			LogItem logItem = new LogItem(new FileInfo(Path.Combine(Folder, fileName)), currentFilePart, ComparessType);
			logItem.Open();
			Items.Add(logItem);
			lastItem = logItem;
			currentFilePart++;
		}

		public void ScanLog()
		{
			Items.Clear();
			string searchPattern = FileNamePrefx + "*.log";
			foreach (string item in Directory.EnumerateFiles(Folder, searchPattern))
			{
				int? num = ParseIndex(Path.GetFileName(item));
				if (num.HasValue)
				{
					currentFilePart = Math.Max(currentFilePart, num.Value);
				}
				Items.Add(new LogItem(new FileInfo(item), num.GetValueOrDefault(), ComparessType));
			}
			Items.Sort((LogItem x, LogItem y) => x.Index - y.Index);
			lastItem = Items.LastOrDefault();
		}

		private static int? ParseIndex(string fn)
		{
			int num = fn.IndexOf('.');
			if (num == -1)
			{
				return null;
			}
			int num2 = fn.IndexOf('_');
			if (num2 == -1)
			{
				return null;
			}
			if (!int.TryParse(fn.AsSpan(num2 + 1, num - num2 - 1), out var result))
			{
				return null;
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private string GetFileName(int? part)
		{
			if (!part.HasValue || part == 0)
			{
				return FileNamePrefx + ".log";
			}
			return $"{FileNamePrefx}_{part}.log";
		}

		public void Dispose()
		{
			foreach (LogItem item in Items)
			{
				item.Dispose();
			}
		}
	}

	internal class LogItem : IDisposable
	{
		public readonly FileInfo File;

		private Stream stream;

		private Stream otherStreamWrite;

		private Stream otherStreamRead;

		private long size;

		private int count;

		public readonly int Index;

		public Stream Stream => stream;

		public bool IsOpen => stream != null;

		public int Count => Volatile.Read(ref count);

		public long Size => Volatile.Read(ref size);

		public ComparessTypes ComparessType { get; }

		public LogItem(FileInfo file, int index, ComparessTypes comparessType)
		{
			File = file;
			Index = index;
			ComparessType = comparessType;
		}

		public void Open()
		{
			stream = File.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
			switch (ComparessType)
			{
			case ComparessTypes.Gzip:
				otherStreamWrite = new GZipStream(stream, CompressionMode.Compress, leaveOpen: false);
				break;
			case ComparessTypes.Deflate:
				otherStreamWrite = new DeflateStream(stream, CompressionMode.Compress, leaveOpen: false);
				break;
			default:
				otherStreamWrite = stream;
				break;
			}
			stream.Seek(0L, SeekOrigin.Begin);
			if (otherStreamWrite != stream)
			{
				switch (ComparessType)
				{
				case ComparessTypes.Gzip:
				{
					using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress, leaveOpen: true))
					{
						count = GetLine(gZipStream);
						size = gZipStream.Length;
					}
					break;
				}
				case ComparessTypes.Deflate:
				{
					using (DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress, leaveOpen: true))
					{
						count = GetLine(deflateStream);
						size = deflateStream.Length;
					}
					break;
				}
				}
			}
			else
			{
				count = GetLine(stream);
				size = stream.Length;
			}
			stream.Seek(0L, SeekOrigin.End);
		}

		public void Close()
		{
			otherStreamRead?.Dispose();
			otherStreamWrite?.Dispose();
			stream?.Dispose();
		}

		public void Write(in SIOTBenchmarkItem item)
		{
			if (!IsOpen)
			{
				Open();
			}
			string value = item.Time.ToString("yyyy/MM/dd HH:mm:ss.fff");
			foreach (KeyValuePair<string, SiotTagValue> data in item.Datas)
			{
				EncodingResult encodingResult = EncodingHelper.SharedEncoding($"{value},{data.Key},{data.Value.Data}{(global::System.Environment.NewLine)}", Encoding.UTF8);
				try
				{
					otherStreamWrite.Write(encodingResult.Buffers, 0, encodingResult.Count);
					size += encodingResult.Count;
				}
				finally
				{
					((IDisposable)encodingResult/*cast due to constrained. prefix*/).Dispose();
				}
			}
			count += item.Datas.Count;
		}

		public void Dispose()
		{
			Close();
		}

		private static int GetLine(Stream stream)
		{
			int num = 0;
			Span<byte> buffer = stackalloc byte[256];
			while (true)
			{
				int num2 = stream.Read(buffer);
				if (num2 == 0)
				{
					break;
				}
				for (int i = 0; i < num2; i++)
				{
					if (buffer[i] == 10)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	private readonly ConcurrentDictionary<string, DayLogItem> fileMap = new ConcurrentDictionary<string, DayLogItem>();

	private readonly ILogger<SIOTBenchmarkLogger> logger;

	private readonly Channel<SIOTBenchmarkItem> channel;

	private Task task;

	private CancellationTokenSource cancellationTokenSource;

	private bool isStarted;

	private Task dtask;

	private CancellationTokenSource dcancellationTokenSource;

	private bool disStarted;

	public int MaxRow { get; }

	public long MaxSize { get; }

	public int KeepDays { get; }

	public string Folder { get; }

	public int Count => channel.Reader.Count;

	public ComparessTypes ComparessType { get; }

	public TimeSpan DeleteCheckTime { get; set; } = TimeSpan.FromHours(1.0);

	public ChannelWriter<SIOTBenchmarkItem> WriteChannel => channel.Writer;

	public bool IsStarted => isStarted;

	public SIOTBenchmarkLogger(int keepDays, int maxRow, long maxSize, string folder, ILogger<SIOTBenchmarkLogger> logger, ComparessTypes comparessTypes = ComparessTypes.None)
	{
		if (!Directory.Exists(folder))
		{
			Directory.CreateDirectory(folder);
		}
		KeepDays = keepDays;
		MaxRow = maxRow;
		MaxSize = maxSize;
		channel = Channel.CreateUnbounded<SIOTBenchmarkItem>();
		this.logger = logger;
		Folder = folder;
		ComparessType = comparessTypes;
	}

	public void Start()
	{
		if (!isStarted)
		{
			Stop();
			cancellationTokenSource = new CancellationTokenSource();
			task = Task.Factory.StartNew((Func<Task>)ProcessAsync, cancellationTokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			isStarted = true;
		}
	}

	public void Stop()
	{
		cancellationTokenSource?.Dispose();
		isStarted = false;
	}

	public void DeleteStart()
	{
		if (!disStarted)
		{
			DeleteStop();
			dcancellationTokenSource = new CancellationTokenSource();
			dtask = Task.Factory.StartNew((Func<Task>)DeleteAsync, dcancellationTokenSource.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			disStarted = true;
		}
	}

	public void DeleteStop()
	{
		dcancellationTokenSource?.Dispose();
		disStarted = false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void Write(SIOTBenchmarkItem item)
	{
		string key = item.Time.ToString("yyyyMMdd");
		fileMap.GetOrAdd(key, (string _) => new DayLogItem(item.Time, Folder, MaxRow, MaxSize, ComparessType)).Write(in item);
	}

	public int DeleteExpireFiles()
	{
		int num = 0;
		foreach (string item in MathExpireFiles())
		{
			File.Delete(item);
			num++;
		}
		return num;
	}

	public IEnumerable<string> MathExpireFiles()
	{
		return Directory.EnumerateFiles(Folder).Where(IsExpire);
	}

	private bool IsExpire(string fn)
	{
		DateTime dateTime = DateTime.ParseExact(Path.GetFileName(fn).Substring(0, 8), "yyyyMMdd", null);
		return (DateTime.Now.Date - dateTime).Days > KeepDays;
	}

	private async Task DeleteAsync()
	{
		CancellationTokenSource cc = dcancellationTokenSource;
		while (!cc.IsCancellationRequested)
		{
			try
			{
				logger.LogInformation("Closing all expire ");
				foreach (KeyValuePair<string, DayLogItem> item in fileMap.ToList())
				{
					if (KeepDays == 0 || (DateTime.Now.Date - item.Value.Time.Date).Days > KeepDays)
					{
						item.Value.Dispose();
						fileMap.Remove(item.Key, out var _);
					}
				}
				logger.LogInformation("Already delete expire file {count}", DeleteExpireFiles());
				await Task.Delay(DeleteCheckTime);
			}
			catch (Exception ex)
			{
				logger.LogError(ex.ToString());
			}
		}
	}

	private async Task ProcessAsync()
	{
		CancellationTokenSource cc = cancellationTokenSource;
		ChannelReader<SIOTBenchmarkItem> reader = channel.Reader;
		while (!cc.IsCancellationRequested)
		{
			try
			{
				Write(await reader.ReadAsync());
			}
			catch (Exception ex)
			{
				logger.LogError(ex.ToString());
			}
		}
	}
}
