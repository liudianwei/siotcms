using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.ViewModels;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Utils;

public class InstallMySQLHelper
{
	private const string _mysqlServerName = "MySQL";

	private ServerDatabaseInstallConfig _config;

	private Process? _process;

	private CancellationTokenSource _cancellationTokenSource;

	private string _batPath;

	private string _mysqlZipPath;

	private ILogger _logger;

	private string _mysqlIniPath;

	private string _targetFile;

	public InstallMySQLHelper(ServerDatabaseInstallConfig config, Process? process, CancellationTokenSource cancellationTokenSource, ILogger logger)
	{
		_config = config;
		_process = process;
		_cancellationTokenSource = cancellationTokenSource;
		_logger = logger;
	}

	public bool Validate(out string? error)
	{
		if (ServiceController.GetServices().Any((ServiceController e) => string.Equals(e.ServiceName, "MySQL", StringComparison.OrdinalIgnoreCase)))
		{
			error = LanguageManager.Instance.Root["Server:Message:MySQLAlreadyInstall", Array.Empty<object>()];
			return false;
		}
		if (!_config.Validate(out error))
		{
			return false;
		}
		string text = Path.Combine(Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory), "ref-bin", "mysql");
		_mysqlZipPath = Directory.GetFiles(text, "mysql*.zip").FirstOrDefault() ?? Path.Combine(text, "mysql-8.0.32-winx64.zip");
		_mysqlIniPath = Directory.GetFiles(text, "*.ini").FirstOrDefault() ?? Path.Combine(text, "my.ini");
		_batPath = Path.Combine(Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory), "install_mysql.bat");
		if (!File.Exists(_mysqlZipPath))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldInvalid", new object[1] { _mysqlZipPath }];
			return false;
		}
		if (!File.Exists(_mysqlIniPath))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldInvalid", new object[1] { _mysqlIniPath }];
			return false;
		}
		if (!File.Exists(_batPath))
		{
			error = LanguageManager.Instance.Root["Server:Message:FieldInvalid", new object[1] { _batPath }];
			return false;
		}
		_targetFile = Path.Combine(_config.Path ?? string.Empty, Path.GetFileNameWithoutExtension(_mysqlZipPath));
		if (Directory.Exists(_targetFile) && Directory.GetFiles(_targetFile).Length != 0)
		{
			error = LanguageManager.Instance.Root["Server:Message:MySQLInstallPathInvalid", new object[1] { _targetFile }];
			return false;
		}
		return true;
	}

	public async Task<string?> InstallAsync(ProgressViewModel progressViewModel)
	{
		string error = null;
		string finalIniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "target.ini");
		try
		{
			File.Copy(_mysqlIniPath, finalIniPath, overwrite: true);
			string contents = File.ReadAllText(finalIniPath).Replace("{{port}}", _config.Port.ToString()).Replace("{{basedir}}", _targetFile);
			File.WriteAllText(finalIniPath, contents);
			string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "install_mysql.log");
			File.WriteAllText(logFile, string.Empty);
			List<string> values = new List<string>
			{
				_targetFile,
				finalIniPath,
				_config.Port.ToString(),
				_config.DefaultPassword,
				"MySQL",
				logFile
			};
			string arguments = "\"" + string.Join("\" \"", values) + "\"";
			_logger.LogInformation("安装mysql-" + arguments);
			await Task.Factory.StartNew(() =>
			{
				Progress<double> progress = new Progress<double>();
				double unzipPart = 0.5;
				progress.ProgressChanged += (object? obj, double e) =>
				{
					progressViewModel.ProcessPercentage = e * unzipPart;
				};
				CancellableZipExtractor.ExtractZipAsync(_mysqlZipPath, _config.Path, _cancellationTokenSource.Token, progress).GetAwaiter().GetResult();
				string patten = "\\((.*?)\\)";
				Task.Factory.StartNew(() =>
				{
					while (!_cancellationTokenSource.IsCancellationRequested)
					{
						string[] source;
						try
						{
							source = ReadAllTextShared(logFile).Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
						}
						catch (IOException)
						{
							Task.Delay(200).GetAwaiter().GetResult();
							continue;
						}
						error = source.LastOrDefault((string e) => e.StartsWith("Error"));
						if (error != null)
						{
							break;
						}
						string text2 = source.LastOrDefault((string e) => Regex.Matches(e, patten).Count > 0);
						if (text2 != null)
						{
							string value = Regex.Matches(text2, patten)[0].Groups[1].Value;
							progressViewModel.ProcessPercentage = (unzipPart + double.Parse(value.Split('/')[0]) / double.Parse(value.Split('/')[1]) * (1.0 - unzipPart)) * 100.0;
						}
						Task.Delay(200).GetAwaiter().GetResult();
					}
				});
				using (_process = Process.Start(new ProcessStartInfo
				{
					FileName = _batPath,
					Arguments = arguments,
					RedirectStandardOutput = true,
					UseShellExecute = false,
					CreateNoWindow = true
				}))
				{
					_process.WaitForExit();
					progressViewModel.ProcessPercentage = 100.0;
					_cancellationTokenSource.Cancel();
					if (error != null)
					{
						RollBackInstallMySQL();
						string[] array = error.Split('-');
						string text = ((array.Length > 1) ? array[1] : array[0]);
						error = LanguageManager.Instance.Root["Server:Message:" + text, Array.Empty<object>()];
					}
					else
					{
						_config.HadInstalled = true;
					}
				}
			});
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "安装数据库");
			error = ex.Message;
		}
		finally
		{
			if (File.Exists(finalIniPath))
			{
				File.Delete(finalIniPath);
			}
		}
		return error;
	}

	public void RollBackInstallMySQL()
	{
		try
		{
			_cancellationTokenSource.Cancel();
			_process?.Kill();
			if (Directory.Exists(_targetFile))
			{
				for (int i = 1; i < 30; i++)
				{
					try
					{
						Directory.Delete(_targetFile, recursive: true);
					}
					catch (Exception)
					{
						Task.Delay(100).GetAwaiter().GetResult();
						continue;
					}
					break;
				}
			}
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C sc delete MySQL",
				UseShellExecute = false,
				CreateNoWindow = true
			});
			process.WaitForExit();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "取消安装数据库");
		}
	}

	private static string ReadAllTextShared(string path)
	{
		using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		using StreamReader streamReader = new StreamReader(stream);
		return streamReader.ReadToEnd();
	}
}
