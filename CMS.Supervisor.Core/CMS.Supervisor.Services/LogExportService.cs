using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Ao.Lang;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NLog;
using NLog.Config;

namespace CMS.Supervisor.Services;

public class LogExportService
{
	private sealed class CountingStream : Stream
	{
		private readonly Stream _inner;

		public long BytesWritten { get; private set; }

		public override bool CanRead => false;

		public override bool CanSeek => false;

		public override bool CanWrite => true;

		public override long Length => _inner.Length;

		public override long Position
		{
			get
			{
				return _inner.Position;
			}
			set
			{
				_inner.Position = value;
			}
		}

		public CountingStream(Stream inner)
		{
			_inner = inner;
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_inner.Write(buffer, offset, count);
			BytesWritten += count;
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken ct)
		{
			BytesWritten += count;
			return _inner.WriteAsync(buffer, offset, count, ct);
		}

		public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default(CancellationToken))
		{
			BytesWritten += buffer.Length;
			return _inner.WriteAsync(buffer, ct);
		}

		public override void Flush()
		{
			_inner.Flush();
		}

		public override Task FlushAsync(CancellationToken ct)
		{
			return _inner.FlushAsync(ct);
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}
	}

	private static readonly HttpClient _httpClient = new HttpClient();

	private readonly AppDataRepository _appDataRepository;

	private readonly IConfiguration _configuration;

	private readonly ILogger<LogExportService> _logger;

	private readonly ProjectService _projectService;

	private readonly AppOptions _appOptions;

	private readonly IFrontendLogCollectorService? _frontendLogCollector;

	public LogExportService(AppDataRepository appDataRepository, IOptions<AppOptions> appOptions, IConfiguration configuration, ILogger<LogExportService> logger, ProjectService projectService, IFrontendLogCollectorService? frontendLogCollector = null)
	{
		_appDataRepository = appDataRepository;
		_appOptions = appOptions.Value;
		_configuration = configuration;
		_logger = logger;
		_projectService = projectService;
		_frontendLogCollector = frontendLogCollector;
	}

	public async Task ExportAsync(DateTime startDate, DateTime endDate, LogExportOptions options, string savePath, IProgress<(int Percent, string Message)> progress, CancellationToken cancellationToken = default(CancellationToken), string? operatorIp = null)
	{
		try
		{
			using FileStream zipStream = new FileStream(savePath, FileMode.Create, FileAccess.Write);
			using ZipArchive zip = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: false);
			await PrepareAndBuildAsync(zip, startDate, endDate, options, progress, cancellationToken);
		}
		catch (OperationCanceledException)
		{
			try
			{
				if (File.Exists(savePath))
				{
					File.Delete(savePath);
				}
			}
			catch
			{
			}
			throw;
		}
		progress.Report((100, string.Empty));
		LogExportCompleted(new FileInfo(savePath).Length, startDate, endDate, operatorIp);
	}

	public async Task ExportToStreamAsync(DateTime startDate, DateTime endDate, LogExportOptions options, Stream output, string? operatorIp = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		CountingStream counting = new CountingStream(output);
		using ZipArchive zip = new ZipArchive(counting, ZipArchiveMode.Create, leaveOpen: true);
		await PrepareAndBuildAsync(zip, startDate, endDate, options, null, cancellationToken);
		LogExportCompleted(counting.BytesWritten, startDate, endDate, operatorIp);
	}

	private async Task PrepareAndBuildAsync(ZipArchive zip, DateTime startDate, DateTime endDate, LogExportOptions options, IProgress<(int Percent, string Message)>? progress, CancellationToken cancellationToken)
	{
		IReadOnlyList<string> softwareLogRootPaths = GetSoftwareLogRootPaths();
		string tempDir = Path.Combine(Path.GetTempPath(), $"cms_log_{Guid.NewGuid():N}");
		Directory.CreateDirectory(tempDir);
		try
		{
			await BuildZipAsync(zip, startDate, endDate, options, softwareLogRootPaths, tempDir, progress, cancellationToken);
		}
		finally
		{
			try
			{
				Directory.Delete(tempDir, recursive: true);
			}
			catch
			{
			}
		}
	}

	private void LogExportCompleted(long bytes, DateTime startDate, DateTime endDate, string? operatorIp)
	{
		string text = FileUtilHelper.FormatBytes(bytes);
		_logger.LogInformation("日志导出完成 | IP: {Ip} | 大小: {Size} | 日期: {Start} ~ {End}", operatorIp ?? "unknown", text, startDate.ToString("yyyy-MM-dd"), endDate.ToString("yyyy-MM-dd"));
	}

	private async Task BuildZipAsync(ZipArchive zip, DateTime startDate, DateTime endDate, LogExportOptions options, IReadOnlyList<string> logPaths, string tempDir, IProgress<(int Percent, string Message)>? progress, CancellationToken cancellationToken)
	{
		ILanguageRoot lang = LanguageManager.Instance.Root;
		string folderSoftware = lang["Server:LogExport:SoftwareLog", Array.Empty<object>()];
		string folderCommunication = lang["Server:LogExport:CommunicationLog", Array.Empty<object>()];
		string folderOs = lang["Server:LogExport:OsLog", Array.Empty<object>()];
		string folderDatabase = lang["Server:LogExport:DatabaseLog", Array.Empty<object>()];
		int totalSteps = CountSteps(options);
		int completedSteps = 0;
		string commPath = GetCommunicationLogPath();
		HashSet<string> swExcluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { commPath };
		if (options.SoftwareLog)
		{
			cancellationToken.ThrowIfCancellationRequested();
			zip.CreateEntry(folderSoftware + "/");
			progress?.Report((CalcPercent(completedSteps, totalSteps), lang["Server:LogExport:ExportingStep_Software", Array.Empty<object>()]));
			foreach (string logPath in logPaths)
			{
				await AddSoftwareLogsAsync(zip, logPath, startDate, endDate, folderSoftware, swExcluded, cancellationToken);
			}
			await FetchDebugExportAsync(zip, "/api/v1/eventdebug/export", $"EventDebug_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.txt", startDate, endDate, folderSoftware, cancellationToken);
			await FetchDebugExportAsync(zip, "/api/v1/datadebug/export", $"DataDebug_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.txt", startDate, endDate, folderSoftware, cancellationToken);
			await FetchFrontLogExportAsync(zip, startDate, endDate, folderSoftware, cancellationToken);
			completedSteps++;
			progress?.Report((CalcPercent(completedSteps, totalSteps), string.Empty));
		}
		if (options.CommunicationLog)
		{
			cancellationToken.ThrowIfCancellationRequested();
			zip.CreateEntry(folderCommunication + "/");
			progress?.Report((CalcPercent(completedSteps, totalSteps), lang["Server:LogExport:ExportingStep_Communication", Array.Empty<object>()]));
			await AddCommunicationLogsAsync(zip, commPath, startDate, endDate, folderCommunication, cancellationToken);
			completedSteps++;
			progress?.Report((CalcPercent(completedSteps, totalSteps), string.Empty));
		}
		if (options.OsLog)
		{
			cancellationToken.ThrowIfCancellationRequested();
			zip.CreateEntry(folderOs + "/");
			progress?.Report((CalcPercent(completedSteps, totalSteps), lang["Server:LogExport:ExportingStep_Os", Array.Empty<object>()]));
			await AddOsLogsAsync(zip, startDate, endDate, tempDir, folderOs, cancellationToken);
			completedSteps++;
			progress?.Report((CalcPercent(completedSteps, totalSteps), string.Empty));
		}
		if (options.DatabaseLog)
		{
			cancellationToken.ThrowIfCancellationRequested();
			zip.CreateEntry(folderDatabase + "/");
			progress?.Report((CalcPercent(completedSteps, totalSteps), lang["Server:LogExport:ExportingStep_Database", Array.Empty<object>()]));
			await AddDatabaseLogsAsync(zip, startDate, endDate, folderDatabase, cancellationToken);
			completedSteps++;
			progress?.Report((CalcPercent(completedSteps, totalSteps), string.Empty));
		}
		progress?.Report((99, lang["Server:LogExport:ExportingStep_Finish", Array.Empty<object>()]));
	}

	private async Task FetchFrontLogExportAsync(ZipArchive zip, DateTime startDate, DateTime endDate, string folderSoftware, CancellationToken cancellationToken)
	{
		if (_appOptions.Mode != RunMode.Vision)
		{
			return;
		}
		IFrontendLogCollectorService frontendLogCollectorService = _frontendLogCollector ?? FrontendLogCollectorRegistry.Current;
		if (frontendLogCollectorService == null)
		{
			return;
		}
		try
		{
			(string, byte[])? tuple = await frontendLogCollectorService.CollectAsync(startDate, endDate, cancellationToken);
			if (tuple.HasValue)
			{
				ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(Path.Combine(folderSoftware, tuple.Value.Item1), CompressionLevel.Fastest);
				using Stream stream = zipArchiveEntry.Open();
				await stream.WriteAsync(tuple.Value.Item2, cancellationToken);
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "导出前端日志失败");
		}
	}

	public async Task<long> GetDatabaseLogSizeAsync(DateTime startDate, DateTime endDate)
	{
		_ = 1;
		try
		{
			ServerDatabaseConfig databaseConfig = _appDataRepository.GetServerStartOptions().DatabaseConfig;
			if (databaseConfig.IsEmpty())
			{
				return -1L;
			}
			if (!IsDatabaseLocal(databaseConfig))
			{
				return -1L;
			}
			List<string> list = await QueryDatabaseLogPathsAsync(databaseConfig);
			if (list.Count == 0)
			{
				return -1L;
			}
			IReadOnlyList<string> dateStrs = BuildDateStrings(startDate, endDate);
			long num = 0L;
			bool anyFound = false;
			foreach (string item in list)
			{
				if (File.Exists(item))
				{
					anyFound = true;
					long num2 = num;
					num = num2 + await CountFilteredLogBytesAsync(item, dateStrs);
				}
			}
			return anyFound ? num : (-1);
		}
		catch
		{
			return -1L;
		}
	}

	public static long GetSoftwareLogSize(IReadOnlyList<string> logPaths, DateTime startDate, DateTime endDate)
	{
		string communicationLogPath = GetCommunicationLogPath();
		HashSet<string> excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { communicationLogPath };
		return logPaths.Sum((string p) => GetSoftwareLogSize(p, startDate, endDate, excluded));
	}

	public static long GetSoftwareLogSize(string logPath, DateTime startDate, DateTime endDate, IReadOnlySet<string>? excludedPaths = null)
	{
		if (!Directory.Exists(logPath))
		{
			return 0L;
		}
		long num = 0L;
		string[] files = Directory.GetFiles(logPath, "*.log");
		foreach (string text in files)
		{
			DateTime date = File.GetLastWriteTime(text).Date;
			if (date >= startDate.Date && date <= endDate.Date)
			{
				num += new FileInfo(text).Length;
			}
		}
		files = Directory.GetFiles(logPath, "*.lnk");
		for (int i = 0; i < files.Length; i++)
		{
			string text2 = FileUtilHelper.ResolveLnkTarget(files[i]);
			if (text2 != null && Directory.Exists(text2))
			{
				num += GetSoftwareLogSizeRecursive(text2, startDate, endDate, excludedPaths);
			}
		}
		files = Directory.GetDirectories(logPath);
		foreach (string text3 in files)
		{
			if (excludedPaths == null || !excludedPaths.Contains(Path.GetFullPath(text3)))
			{
				num += GetSoftwareLogSizeRecursive(text3, startDate, endDate, excludedPaths);
			}
		}
		return num;
	}

	private static long GetSoftwareLogSizeRecursive(string dir, DateTime startDate, DateTime endDate, IReadOnlySet<string>? excludedPaths = null)
	{
		long num = 0L;
		string[] files = Directory.GetFiles(dir, "*.log");
		foreach (string text in files)
		{
			DateTime date = File.GetLastWriteTime(text).Date;
			if (date >= startDate.Date && date <= endDate.Date)
			{
				num += new FileInfo(text).Length;
			}
		}
		files = Directory.GetFiles(dir, "*.lnk");
		for (int i = 0; i < files.Length; i++)
		{
			string text2 = FileUtilHelper.ResolveLnkTarget(files[i]);
			if (text2 != null && Directory.Exists(text2))
			{
				num += GetSoftwareLogSizeRecursive(text2, startDate, endDate, excludedPaths);
			}
		}
		files = Directory.GetDirectories(dir);
		foreach (string text3 in files)
		{
			if (excludedPaths == null || !excludedPaths.Contains(Path.GetFullPath(text3)))
			{
				num += GetSoftwareLogSizeRecursive(text3, startDate, endDate, excludedPaths);
			}
		}
		return num;
	}

	public static long GetCommunicationLogSize(string siotPath, DateTime startDate, DateTime endDate)
	{
		if (!Directory.Exists(siotPath))
		{
			return 0L;
		}
		long num = 0L;
		string[] files = Directory.GetFiles(siotPath, "*", SearchOption.AllDirectories);
		foreach (string text in files)
		{
			DateTime date = File.GetLastWriteTime(text).Date;
			if (date >= startDate.Date && date <= endDate.Date)
			{
				num += new FileInfo(text).Length;
			}
		}
		return num;
	}

	public static long CountOsLogEvents(DateTime startDate, DateTime endDate)
	{
		DateTime value = startDate.Date.ToUniversalTime();
		DateTime value2 = endDate.Date.AddDays(1.0).ToUniversalTime();
		string query = $"*[System[TimeCreated[@SystemTime>='{value:o}' and @SystemTime<'{value2:o}']]]";
		long num = 0L;
		string[] array = new string[2] { "Application", "System" };
		foreach (string path in array)
		{
			try
			{
				using EventLogReader eventLogReader = new EventLogReader(new EventLogQuery(path, PathType.LogName, query));
				EventRecord eventRecord;
				while ((eventRecord = eventLogReader.ReadEvent()) != null)
				{
					num++;
					eventRecord.Dispose();
				}
			}
			catch
			{
			}
		}
		return num;
	}

	public Task<long> GetEventDebugCountAsync(DateTime startDate, DateTime endDate)
	{
		return FetchDebugCountAsync("/api/v1/eventdebug/count", startDate, endDate);
	}

	public Task<long> GetDataDebugCountAsync(DateTime startDate, DateTime endDate)
	{
		return FetchDebugCountAsync("/api/v1/datadebug/count", startDate, endDate);
	}

	private async Task<long> FetchDebugCountAsync(string apiPath, DateTime startDate, DateTime endDate)
	{
		if (_appOptions.Mode != RunMode.Vision)
		{
			return 0L;
		}
		int port = _appDataRepository.GetServerStartOptions().Port;
		string value = startDate.Date.ToString("yyyy-MM-ddTHH:mm:ss");
		string value2 = endDate.Date.AddDays(1.0).AddMilliseconds(-1.0).ToString("yyyy-MM-ddTHH:mm:ss.fff");
		string requestUri = $"http://127.0.0.1:{port}{apiPath}?startTime={value}&endTime={value2}";
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
		string value3 = _projectService.CurrentProject?.Id;
		if (!string.IsNullOrEmpty(value3))
		{
			httpRequestMessage.Headers.Add("X-Project", value3);
		}
		HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(httpRequestMessage);
		httpResponseMessage.EnsureSuccessStatusCode();
		return long.Parse((await httpResponseMessage.Content.ReadAsStringAsync()).Trim());
	}

	private async Task FetchDebugExportAsync(ZipArchive zip, string apiPath, string fileName, DateTime startDate, DateTime endDate, string folderName, CancellationToken cancellationToken)
	{
		if (_appOptions.Mode != RunMode.Vision)
		{
			return;
		}
		try
		{
			int port = _appDataRepository.GetServerStartOptions().Port;
			string value = startDate.Date.ToString("yyyy-MM-ddTHH:mm:ss");
			string value2 = endDate.Date.AddDays(1.0).AddMilliseconds(-1.0).ToString("yyyy-MM-ddTHH:mm:ss.fff");
			string requestUri = $"http://127.0.0.1:{port}{apiPath}?startTime={value}&endTime={value2}";
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri);
			string value3 = _projectService.CurrentProject?.Id;
			if (!string.IsNullOrEmpty(value3))
			{
				httpRequestMessage.Headers.Add("X-Project", value3);
			}
			HttpResponseMessage httpResponseMessage = await _httpClient.SendAsync(httpRequestMessage, cancellationToken);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				byte[] array = await httpResponseMessage.Content.ReadAsByteArrayAsync(cancellationToken);
				ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(Path.Combine(folderName, fileName), CompressionLevel.Fastest);
				using Stream stream = zipArchiveEntry.Open();
				await stream.WriteAsync(array, cancellationToken);
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "导出调试日志失败: {Api}", apiPath);
		}
	}

	public static string GetLogRootPath()
	{
		LoggingConfiguration configuration = LogManager.Configuration;
		string text = ((configuration == null) ? null : ((object)configuration.Variables["Rootdir"])?.ToString());
		return Path.Combine(AppContext.BaseDirectory, string.IsNullOrWhiteSpace(text) ? "logs" : text);
	}

	public static string GetCommunicationLogPath()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "ref-bin", "siot", "Local.conf");
		if (File.Exists(path))
		{
			string text = new ConfigurationBuilder().AddIniFile(path, optional: true).Build()["LOG_PATH"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), text));
			}
		}
		return Path.Combine(GetLogRootPath(), "siot");
	}

	public static IReadOnlyList<string> GetSoftwareLogRootPaths()
	{
		HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> paths = new List<string>();
		LoggingConfiguration configuration = LogManager.Configuration;
		string text = ((configuration == null) ? null : ((object)configuration.Variables["Rootdir"])?.ToString());
		TryAdd(Path.Combine(AppContext.BaseDirectory, string.IsNullOrWhiteSpace(text) ? "logs" : text));
		string text2 = Path.Combine(AppContext.BaseDirectory, "host", "NLog.config");
		if (File.Exists(text2))
		{
			string text3 = ReadNLogVariable(text2, "Rootdir");
			if (!string.IsNullOrWhiteSpace(text3))
			{
				TryAdd(Path.Combine(AppContext.BaseDirectory, "host", text3));
			}
		}
		return paths;
		void TryAdd(string raw)
		{
			string fullPath = Path.GetFullPath(raw);
			if (seen.Add(fullPath))
			{
				paths.Add(fullPath);
			}
		}
	}

	private static string? ReadNLogVariable(string configPath, string variableName)
	{
		try
		{
			XDocument xDocument = XDocument.Load(configPath);
			XNamespace xNamespace = "http://www.nlog-project.org/schemas/NLog.xsd";
			return xDocument.Descendants(xNamespace + "variable").FirstOrDefault((XElement e) => string.Equals(e.Attribute("name")?.Value, variableName, StringComparison.OrdinalIgnoreCase))?.Attribute("value")?.Value;
		}
		catch
		{
			return null;
		}
	}

	private static IReadOnlyList<string> BuildDateStrings(DateTime startDate, DateTime endDate)
	{
		int num = (endDate.Date - startDate.Date).Days + 1;
		List<string> list = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(startDate.Date.AddDays(i).ToString("yyyy-MM-dd"));
		}
		return list;
	}

	private static async Task<long> CountFilteredLogBytesAsync(string filePath, IReadOnlyList<string> dateStrs, CancellationToken cancellationToken = default(CancellationToken))
	{
		long count = 0L;
		using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using StreamReader reader = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		string line;
		while ((line = await reader.ReadLineAsync()) != null)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (dateStrs.Any((string ds) => line.Contains(ds)))
			{
				count += Encoding.UTF8.GetByteCount(line) + 2;
			}
		}
		return count;
	}

	private static async Task CopyFileToZipEntryAsync(ZipArchive zip, string filePath, string entryName, CompressionLevel level, CancellationToken cancellationToken = default(CancellationToken))
	{
		ZipArchiveEntry zipArchiveEntry = zip.CreateEntry(entryName, level);
		using Stream entryStream = zipArchiveEntry.Open();
		using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		await fs.CopyToAsync(entryStream, cancellationToken);
	}

	private async Task AddSoftwareLogsAsync(ZipArchive zip, string logPath, DateTime startDate, DateTime endDate, string folderName, IReadOnlySet<string>? excludedPaths = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		foreach (var (filePath, path) in CollectLogFiles(logPath, startDate, endDate, excludedPaths))
		{
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				await CopyFileToZipEntryAsync(zip, filePath, Path.Combine(folderName, path), CompressionLevel.Fastest, cancellationToken);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "跳过文件: {File}", filePath);
			}
		}
	}

	private IEnumerable<(string FilePath, string EntryName)> CollectLogFiles(string rootPath, DateTime startDate, DateTime endDate, IReadOnlySet<string>? excludedPaths = null)
	{
		if (!Directory.Exists(rootPath))
		{
			yield break;
		}
		string[] files = Directory.GetFiles(rootPath, "*.log");
		foreach (string text in files)
		{
			DateTime date = File.GetLastWriteTime(text).Date;
			if (date >= startDate.Date && date <= endDate.Date)
			{
				yield return (FilePath: text, EntryName: Path.GetFileName(text));
			}
		}
		files = Directory.GetFiles(rootPath, "*.lnk");
		foreach (string text2 in files)
		{
			string text3 = FileUtilHelper.ResolveLnkTarget(text2);
			if (text3 == null || !Directory.Exists(text3))
			{
				continue;
			}
			string lnkName = Path.GetFileNameWithoutExtension(text2);
			foreach (var item in CollectLogFiles(text3, startDate, endDate, excludedPaths))
			{
				yield return (FilePath: item.FilePath, EntryName: Path.Combine(lnkName, item.EntryName));
			}
		}
		files = Directory.GetDirectories(rootPath);
		foreach (string lnkName in files)
		{
			if (excludedPaths != null && excludedPaths.Contains(Path.GetFullPath(lnkName)))
			{
				continue;
			}
			string dirName = Path.GetFileName(lnkName);
			string[] files2 = Directory.GetFiles(lnkName, "*.lnk");
			for (int j = 0; j < files2.Length; j++)
			{
				string text4 = FileUtilHelper.ResolveLnkTarget(files2[j]);
				if (text4 == null || !Directory.Exists(text4))
				{
					continue;
				}
				foreach (var item2 in CollectLogFiles(text4, startDate, endDate, excludedPaths))
				{
					yield return (FilePath: item2.FilePath, EntryName: Path.Combine(dirName, item2.EntryName));
				}
			}
			foreach (var item3 in CollectLogFiles(lnkName, startDate, endDate, excludedPaths))
			{
				yield return (FilePath: item3.FilePath, EntryName: Path.Combine(dirName, item3.EntryName));
			}
		}
	}

	private async Task AddCommunicationLogsAsync(ZipArchive zip, string siotPath, DateTime startDate, DateTime endDate, string folderName, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!Directory.Exists(siotPath))
		{
			return;
		}
		string[] files = Directory.GetFiles(siotPath, "*", SearchOption.AllDirectories);
		foreach (string file in files)
		{
			cancellationToken.ThrowIfCancellationRequested();
			DateTime date = File.GetLastWriteTime(file).Date;
			if (!(date < startDate.Date) && !(date > endDate.Date))
			{
				try
				{
					string entryName = Path.Combine(folderName, Path.GetRelativePath(siotPath, file));
					await CopyFileToZipEntryAsync(zip, file, entryName, CompressionLevel.Fastest, cancellationToken);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception exception)
				{
					_logger.LogWarning(exception, "跳过文件: {File}", file);
				}
			}
		}
	}

	private async Task AddOsLogsAsync(ZipArchive zip, DateTime startDate, DateTime endDate, string tempDir, string folderName, CancellationToken cancellationToken)
	{
		string startUtc = startDate.Date.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.000Z");
		string endUtc = endDate.Date.AddDays(1.0).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.000Z");
		string[] array = new string[2] { "Application", "System" };
		foreach (string logName in array)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string tempFile = Path.Combine(tempDir, logName + ".evtx");
			string value = $"*[System[TimeCreated[@SystemTime>='{startUtc}' and @SystemTime<'{endUtc}']]]";
			try
			{
				using Process proc = new Process();
				proc.StartInfo = new ProcessStartInfo
				{
					FileName = "wevtutil",
					Arguments = $"epl {logName} \"{tempFile}\" /q:\"{value}\"",
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardError = true
				};
				proc.Start();
				await proc.WaitForExitAsync(cancellationToken);
				if (File.Exists(tempFile))
				{
					zip.CreateEntryFromFile(tempFile, Path.Combine(folderName, logName + ".evtx"), CompressionLevel.Fastest);
				}
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "导出OS日志失败: {Log}", logName);
			}
		}
	}

	private async Task AddDatabaseLogsAsync(ZipArchive zip, DateTime startDate, DateTime endDate, string folderName, CancellationToken cancellationToken)
	{
		_ = 1;
		try
		{
			ServerDatabaseConfig databaseConfig = _appDataRepository.GetServerStartOptions().DatabaseConfig;
			if (databaseConfig.IsEmpty() || !IsDatabaseLocal(databaseConfig))
			{
				return;
			}
			List<string> list = await QueryDatabaseLogPathsAsync(databaseConfig, cancellationToken);
			BuildDateStrings(startDate, endDate);
			foreach (string item in list)
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (File.Exists(item))
				{
					DateTime date = File.GetLastWriteTime(item).Date;
					if (!(date < startDate.Date) && !(date > endDate.Date))
					{
						string entryName = Path.Combine(folderName, Path.GetFileName(item));
						await CopyFileToZipEntryAsync(zip, item, entryName, CompressionLevel.Fastest, cancellationToken);
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "导出数据库日志失败");
		}
	}

	private async Task<List<string>> QueryDatabaseLogPathsAsync(ServerDatabaseConfig dbConfig, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 3;
		try
		{
			using DbConnection conn = CheckHelper.GetConnection(_configuration, dbConfig);
			await conn.OpenAsync(cancellationToken);
			if (dbConfig.Type == ServerDatabaseType.MySQL)
			{
				return await QueryMySqlLogPathsAsync(conn, cancellationToken);
			}
			using DbCommand cmd = conn.CreateCommand();
			cmd.CommandText = dbConfig.Type switch
			{
				ServerDatabaseType.SQLServer => "SELECT CAST(SERVERPROPERTY('ErrorLogFileName') AS NVARCHAR(MAX))", 
				ServerDatabaseType.PostgreSQL => "SHOW log_directory", 
				_ => null, 
			};
			if (cmd.CommandText == null)
			{
				return new List<string>();
			}
			using DbDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
			if (await reader.ReadAsync(cancellationToken))
			{
				string text = reader.GetString(0);
				if (!string.IsNullOrWhiteSpace(text))
				{
					return new List<string> { text };
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "查询数据库日志路径失败");
		}
		return new List<string>();
	}

	private static async Task<List<string>> QueryMySqlLogPathsAsync(DbConnection conn, CancellationToken cancellationToken = default(CancellationToken))
	{
		string logError = null;
		string dataDir = null;
		string slowQueryLog = null;
		string slowQueryLogFile = null;
		using DbCommand cmd = conn.CreateCommand();
		cmd.CommandText = "SHOW VARIABLES WHERE Variable_name IN ('log_error', 'datadir', 'slow_query_log', 'slow_query_log_file')";
		using DbDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
		while (await reader.ReadAsync(cancellationToken))
		{
			string text = reader.GetString(0);
			string text2 = reader.GetString(1);
			switch (text.ToLowerInvariant())
			{
			case "log_error":
				logError = text2;
				break;
			case "datadir":
				dataDir = text2;
				break;
			case "slow_query_log":
				slowQueryLog = text2;
				break;
			case "slow_query_log_file":
				slowQueryLogFile = text2;
				break;
			}
		}
		List<string> list = new List<string>();
		string text3 = ResolveMySqlPath(logError, dataDir);
		if (text3 != null)
		{
			list.Add(text3);
		}
		if (string.Equals(slowQueryLog, "ON", StringComparison.OrdinalIgnoreCase))
		{
			string text4 = ResolveMySqlPath(slowQueryLogFile, dataDir);
			if (text4 != null)
			{
				list.Add(text4);
			}
		}
		return list;
	}

	private static string? ResolveMySqlPath(string? path, string? dataDir)
	{
		if (string.IsNullOrWhiteSpace(path) || string.Equals(path, "stderr", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		if (Path.IsPathRooted(path))
		{
			return path;
		}
		if (string.IsNullOrWhiteSpace(dataDir))
		{
			return null;
		}
		return Path.GetFullPath(Path.Combine(dataDir, path));
	}

	private static bool IsDatabaseLocal(ServerDatabaseConfig dbConfig)
	{
		string text = dbConfig.Host?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		if (!text.Equals("localhost", StringComparison.OrdinalIgnoreCase) && !(text == "127.0.0.1") && !(text == "::1") && !text.Equals(".", StringComparison.Ordinal))
		{
			return text.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static int CountSteps(LogExportOptions options)
	{
		int num = 0;
		if (options.SoftwareLog)
		{
			num++;
		}
		if (options.CommunicationLog)
		{
			num++;
		}
		if (options.OsLog)
		{
			num++;
		}
		if (options.DatabaseLog)
		{
			num++;
		}
		if (num != 0)
		{
			return num;
		}
		return 1;
	}

	private static int CalcPercent(int completedSteps, int totalSteps)
	{
		return (int)((double)completedSteps * 95.0 / (double)totalSteps);
	}
}
