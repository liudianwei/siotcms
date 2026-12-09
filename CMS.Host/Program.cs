using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using Autofac.Extensions.DependencyInjection;
using CMS.Core;
using CMS.Data.Stressing;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Environment;
using CMS.Explorer.Plugin.Project;
using CMS.Explorer.Plugin.View;
using CMS.Framework.Authorization.Utils;
using CMS.Framework.Diagnostics;
using CMS.Host.Internals;
using CMS.Plugin.Alarm;
using CMS.Plugin.AuthorityManagement;
using CMS.Plugin.CardLogin;
using CMS.Plugin.Connection;
using CMS.Plugin.Data;
using CMS.Plugin.DataEvent;
using CMS.Plugin.DataMiningTry;
using CMS.Plugin.Debugs;
using CMS.Plugin.DeviceStats;
using CMS.Plugin.Formula;
using CMS.Plugin.HistoricArchive;
using CMS.Plugin.Interaction;
using CMS.Plugin.LogManagement;
using CMS.Plugin.MultipleLanguage;
using CMS.Plugin.RuntimeVariable;
using CMS.Plugin.ScheduledTask;
using CMS.Plugin.Scripts;
using CMS.Plugin.Spc;
using CMS.Plugin.Trend;
using CMS.Plugin.UserBehaviorAnalysis;
using CMS.Plugin.Variable;
using CMS.Plugin.VariableTimingData;
using CMS.Project;
using CMS.Project.Abstractions;
using CommandDotNet;
using CommandDotNet.Tokens;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using NLog.Extensions.Logging;
using SYC.Plugin;
using SYC.Tool.Redis.Abstractions;
using Spectre.Console;

namespace CMS.Host;

public class Program
{
	internal static class ProjectBackupConsts
	{
		public const string BackupFolderName = "backup";

		public const string BackupDesignFileName = "backup.design";
	}

	internal class DataBackupModel
	{
		public string DataSourceProviderName { get; set; }
	}

	internal static IHost? _host;

	internal static CancellationTokenSource _hostTokenSource = new CancellationTokenSource();

	internal static readonly PluginCollection modules = new PluginCollection
	{
		new CorePlugin(),
		new ViewPlugin(),
		new VariablePlugin(),
		new DataPlugin(),
		new ProjectPlugin(),
		new RuntimeVariablePlugin(),
		new LogManagementPlugin(),
		new AuthorityManagementPlugin(),
		new DataMiningTryPlugin(),
		new AlarmPlugin(),
		new DataEventPlugin(),
		new MultipleLanguagePlugin(),
		new VariableTimingDataPlugin(),
		new ConnectionPlugin(),
		new TrendPlugin(),
		new HistoricArchivePlugin(),
		new ScriptsPlugin(),
		new SpecialLoginPlugin(),
		new FormulaPlugin(),
		new DeviceStatsPlugin(),
		new SpcPlugin(),
		new ScheduledTaskPlugin(),
		new UserBehaviorAnalysisEntry(),
		new InteractionPlugin(),
		new DebugsPlugin()
	};

	internal static Task? runTask;

	[Subcommand(RenameAs = "plugins")]
	public Plugins Plugins { get; set; }

	[Subcommand(RenameAs = "env")]
	public Env Environmemt { get; set; }

	[Subcommand(RenameAs = "debug")]
	public Dbg Dbg { get; set; }

	[Subcommand(RenameAs = "events")]
	public Events Events { get; set; }

	[Subcommand(RenameAs = "logs")]
	public Logs Logs { get; set; }

	[Subcommand(RenameAs = "cfg")]
	public Config Config { get; set; }

	internal static ILogger? Logger { get; private set; }

	internal static CancellationTokenSource ProgramLifeTokenSource { get; private set; } = new CancellationTokenSource();

	public static IHostBuilder CreateHostBuilder(string[] args)
	{
		return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args).ConfigureAppConfiguration((HostBuilderContext context, IConfigurationBuilder builder) =>
		{
			builder.AddEnvironmentVariables("ASPNETCORE_");
			AddPluginConfiguration(builder, context);
		}).ConfigureWebHostDefaults((IWebHostBuilder webBuilder) =>
		{
			webBuilder.ConfigureKestrel((KestrelServerOptions options) =>
			{
				options.Limits.MaxRequestBodySize = 10000000000L;
			});
			webBuilder.UseStartup((WebHostBuilderContext x) => new HostStartup(x, modules, new DiagnosticProviderManager()));
		})
			.UseServiceProviderFactory(new AutofacServiceProviderFactory());
	}

	internal void Init(string[] args)
	{
		AppEnvironment env = new AppEnvironment();
		IHostBuilder hostBuilder = CreateHostBuilder(args);
		hostBuilder.ConfigureServices((IServiceCollection services) =>
		{
			services.AddSingleton(env);
		});
		_host = hostBuilder.Build();
		env.StartupTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		env.InstanceHash = GetInstanceHash();
		env.SN = MachineId.Value();
		PrewarmBackgroundInfrastructure();
	}

	private void PrewarmBackgroundInfrastructure()
	{
		if (_host == null)
		{
			return;
		}
		Activity current = Activity.Current;
		Activity.Current = null;
		try
		{
			if (ExecutionContext.IsFlowSuppressed())
			{
				IServiceProvider services = _host.Services;
				ILogger<Program> requiredService = services.GetRequiredService<ILogger<Program>>();
				requiredService.LogInformation("Prewarming background infrastructure");
				PrewarmLogging(requiredService);
				PrewarmConfigurationWatchers(services, requiredService);
				PrewarmLanguageServices(services, requiredService);
				PrewarmRedis(services, requiredService);
				PrewarmRuntimeDatabase(services, requiredService);
				return;
			}
			using (ExecutionContext.SuppressFlow())
			{
				IServiceProvider services2 = _host.Services;
				ILogger<Program> requiredService2 = services2.GetRequiredService<ILogger<Program>>();
				requiredService2.LogInformation("Prewarming background infrastructure");
				PrewarmLogging(requiredService2);
				PrewarmConfigurationWatchers(services2, requiredService2);
				PrewarmLanguageServices(services2, requiredService2);
				PrewarmRedis(services2, requiredService2);
				PrewarmRuntimeDatabase(services2, requiredService2);
			}
		}
		catch (Exception exception)
		{
			Logger?.LogWarning(exception, "Prewarm background infrastructure failed");
		}
		finally
		{
			Activity.Current = current;
		}
	}

	private static void PrewarmLogging(ILogger logger)
	{
		logger.LogInformation("Prewarmed logging infrastructure");
	}

	private static void PrewarmConfigurationWatchers(IServiceProvider services, ILogger logger)
	{
		try
		{
			if (!(services.GetService<IConfiguration>() is IConfigurationRoot configurationRoot))
			{
				return;
			}
			configurationRoot.GetReloadToken();
			foreach (FileConfigurationProvider item in configurationRoot.Providers.OfType<FileConfigurationProvider>())
			{
				item.GetReloadToken();
			}
			configurationRoot.AsEnumerable().FirstOrDefault();
			logger.LogInformation("Prewarmed configuration reload watchers");
		}
		catch (Exception exception)
		{
			logger.LogWarning(exception, "Prewarm configuration reload watchers failed");
		}
	}

	private static void PrewarmLanguageServices(IServiceProvider services, ILogger logger)
	{
		try
		{
			services.GetService<ILanguageService>();
			_ = services.GetService<IStringLocalizerFactory>()?.Create(typeof(Program))["prewarm"];
			logger.LogInformation("Prewarmed language services");
		}
		catch (Exception exception)
		{
			logger.LogWarning(exception, "Prewarm language services failed");
		}
	}

	private static void PrewarmRedis(IServiceProvider services, ILogger logger)
	{
		try
		{
			IRedisClient requiredService = services.GetRequiredService<IRedisClient>();
			requiredService.Init().Wait();
			logger.LogInformation("Connected to redis");
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Connect redis error");
		}
	}

	private static void PrewarmRuntimeDatabase(IServiceProvider services, ILogger logger)
	{
		try
		{
			IDataRuntimeConfig service = services.GetService<IDataRuntimeConfig>();
			IDataSourceProvider dataSourceProvider = service?.GetCurrentProvider();
			if (service?.CurrentIntangible == null || dataSourceProvider == null)
			{
				return;
			}
			if (KnowsDbCode.IsPostgreSql(dataSourceProvider.Name))
			{
				AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", isEnabled: true);
			}
			string databaseName = ResolveRuntimeDatabaseName(services, logger);
			using DbConnection dbConnection = CreateRuntimePrewarmConnection(services, service, dataSourceProvider, databaseName);
			dbConnection.Open();
			logger.LogInformation("Prewarmed runtime database connection for {databaseType}", dataSourceProvider.Name);
		}
		catch (Exception exception)
		{
			logger.LogWarning(exception, "Prewarm runtime database connection failed");
		}
	}

	private static DbConnection CreateRuntimePrewarmConnection(IServiceProvider services, IDataRuntimeConfig runtimeConfig, IDataSourceProvider provider, string? databaseName)
	{
		if (!string.IsNullOrWhiteSpace(databaseName))
		{
			return runtimeConfig.GetDbConnection(databaseName);
		}
		string text = services.GetRequiredService<IConfiguration>()["ConnectionString:Runtime"];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("ConnectionString:Runtime is not configured");
		}
		return runtimeConfig.CurrentIntangible.Get<DbConnection, string>(text);
	}

	private static string? ResolveRuntimeDatabaseName(IServiceProvider services, ILogger logger)
	{
		try
		{
			using IServiceScope serviceScope = services.CreateScope();
			CMS.Project.Project project = serviceScope.ServiceProvider.GetService<IProjectAccessor>()?.GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
				.GetResult();
			if (project?.Info?.Id == null)
			{
				return null;
			}
			return project.Info.Id.ToLowerInvariant() + "_runtime";
		}
		catch (Exception exception)
		{
			logger.LogDebug(exception, "Runtime database name is unavailable during prewarm, fallback to base connection string");
			return null;
		}
	}

	private string GetInstanceHash()
	{
		AppInstanceHashBuilder appInstanceHashBuilder = new AppInstanceHashBuilder();
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		appInstanceHashBuilder.AddItem(new HashItemInfo
		{
			Name = "Program",
			Properties = new Dictionary<string, string>
			{
				{
					"Version",
					FileVersionInfo.GetVersionInfo(executingAssembly.Location).FileVersion ?? string.Empty
				},
				{
					"GetCreationTime",
					File.GetCreationTime(executingAssembly.Location).ToString("o")
				},
				{
					"GetLastWriteTime",
					File.GetLastWriteTime(executingAssembly.Location).ToString("o")
				}
			}
		});
		IEnumerable<Assembly> source = from x in modules.GetAllPlugin()
			select x.GetType().Assembly;
		appInstanceHashBuilder.AddItems(source.Select((Assembly x) => new HashItemInfo
		{
			Name = x.GetName().Name,
			Properties = new Dictionary<string, string>
			{
				{ "FullName", x.FullName },
				{ "Location", x.Location },
				{
					"Version",
					FileVersionInfo.GetVersionInfo(x.Location).FileVersion ?? string.Empty
				},
				{
					"GetCreationTime",
					File.GetCreationTime(x.Location).ToString("o")
				},
				{
					"GetLastWriteTime",
					File.GetLastWriteTime(x.Location).ToString("o")
				}
			}
		}));
		return appInstanceHashBuilder.Build();
	}

	private static void AddPluginConfiguration(IConfigurationBuilder configurationBuilder, HostBuilderContext context)
	{
		IConfigurationRoot configurationRoot = configurationBuilder.Build();
		string path = configurationRoot["PluginPath"];
		string path2 = Path.Combine(AppContext.BaseDirectory, path);
		if (!Directory.Exists(path2))
		{
			return;
		}
		string text = ".deps.json";
		string[] directories = Directory.GetDirectories(path2);
		string[] array = directories;
		foreach (string path3 in array)
		{
			foreach (string item in Directory.EnumerateFiles(path3, "*" + text, SearchOption.AllDirectories))
			{
				string directoryName = Path.GetDirectoryName(item);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					string path4 = Path.Combine(directoryName, "appsettings.json");
					if (File.Exists(path4))
					{
						configurationBuilder.AddJsonFile(path4, optional: true, reloadOnChange: true);
					}
					string path5 = Path.Combine(directoryName, "appsettings." + context.HostingEnvironment.EnvironmentName + ".json");
					if (File.Exists(path5))
					{
						configurationBuilder.AddJsonFile(path5, optional: true, reloadOnChange: true);
					}
				}
			}
		}
	}

	private ProgramResults OnBackup(BackupOptions options)
	{
		Logger?.LogInformation("Start backup");
		if (!File.Exists(options.ProjectPath))
		{
			Logger?.LogInformation("Project file not found");
			return ProgramResults.ProjectFileNotExist;
		}
		if (!Directory.Exists(options.OutputDirPath))
		{
			Directory.CreateDirectory(options.OutputDirPath);
		}
		Task task = Task.Run(async () =>
		{
			IProjectFile requiredService = _host.Services.GetRequiredService<IProjectFile>();
			IProjectPacker packer = _host.Services.GetRequiredService<IProjectPacker>();
			IProjectRunner projectRunner = _host.Services.GetRequiredService<IProjectRunner>();
			CMS.Project.Project project = await requiredService.GetProjectAsync(options.ProjectPath);
			packer.UseProject(project);
			await projectRunner.RunAsync(project, upgrade: false);
			IList<string> ids = null;
			if (options.All)
			{
				ids = (from x in _host.Services.GetServices<IBackupPackageFactory>()
					select x.Id).ToList();
			}
			else if (!string.IsNullOrEmpty(options.Ids))
			{
				ids = (from x in options.Ids.Split(',')
					select x.Trim()).ToList();
			}
			if (packer is IProjectPackerAllable projectPackerAllable)
			{
				projectPackerAllable.All = options.All;
			}
			string text = await packer.PackAsync(options.OutputDirPath, ids);
			Logger?.LogInformation("Backup project to {0}", text);
		});
		task.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
		return ProgramResults.Normal;
	}

	private ProgramResults OnClean(CleanOptions options)
	{
		Logger?.LogInformation("Start clean");
		if (!File.Exists(options.ProjectPath))
		{
			Logger?.LogInformation("Project file not found");
			return ProgramResults.ProjectFileNotExist;
		}
		UseStartupProject(options.ProjectPath);
		Task task = Task.Run(async () =>
		{
			IList<string> ids = null;
			if (options.All)
			{
				ids = (from x in _host.Services.GetServices<IBackupPackageFactory>()
					select x.Id).ToList();
			}
			else if (!string.IsNullOrEmpty(options.Ids))
			{
				ids = (from x in options.Ids.Split(',')
					select x.Trim()).ToList();
			}
			IProjectFile requiredService = _host.Services.GetRequiredService<IProjectFile>();
			IProjectCleaner cleaner = _host.Services.GetRequiredService<IProjectCleaner>();
			CMS.Project.Project project = await requiredService.GetProjectAsync(options.ProjectPath);
			try
			{
				cleaner.UseProject(project);
				await cleaner.CleanAsync(project, ids);
				Logger?.LogInformation("Clean project for {0}", project.Info.Id);
			}
			catch (Exception ex)
			{
				Logger?.LogError(ex, ex.Message);
			}
		});
		task.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
		return ProgramResults.Normal;
	}

	[Command("backup", Description = "Backup the project")]
	public void Backup(CommandContext appArg, BackupOptions options)
	{
		Init(appArg.Original.Args.ToArray());
		ProgramResults exitCode = OnBackup(options);
		System.Environment.Exit((int)exitCode);
	}

	[Command("listdpf", Description = "List data package factory")]
	public void List(CommandContext appArg)
	{
		Init(appArg.Original.Args.ToArray());
		List<IBackupPackageFactory> value = _host.Services.GetServices<IBackupPackageFactory>().ToList();
		Console.WriteLine("listdpstarted");
		Console.WriteLine(JsonSerializer.Serialize(value));
		Console.WriteLine("listdpend");
		System.Environment.Exit(0);
	}

	[Command("restore", Description = "Restore the project")]
	public void Restore(CommandContext appArg, RestoreOptions options)
	{
		Init(appArg.Original.Args.ToArray());
		ProgramResults exitCode = OnRestore(options);
		System.Environment.Exit((int)exitCode);
	}

	[Command("clean", Description = "Clean the project")]
	public void Clean(CommandContext appArg, CleanOptions options)
	{
		Init(appArg.Original.Args.ToArray());
		ProgramResults exitCode = OnClean(options);
		System.Environment.Exit((int)exitCode);
	}

	[Command("run", Description = "Run the web app, if no run can use -d to detach run")]
	[DefaultCommand]
	public void Run(CommandContext appArg, RunOptions options)
	{
		if (_host != null)
		{
			Console.Error.WriteLine("The app is already started!");
			return;
		}
		Init(appArg.Original.Args.ToArray());
		OnRun(options, out Task task);
		if (!options.Detach)
		{
			task?.GetAwaiter().GetResult();
		}
	}

	[Command("cls", Description = "Clear the console, like cmd cls")]
	public void Clear()
	{
		Console.Clear();
	}

	internal static bool CheckAndPrintIsRunning()
	{
		if (_host == null)
		{
			Console.WriteLine("No any run....");
			return false;
		}
		return true;
	}

	[Command("running", Description = "Check web app is running")]
	public void Running()
	{
		AnsiConsole.MarkupLine($"[yellow]{_host != null}[/]");
	}

	[Command("stop", Description = "Stop the web app, if running")]
	public async Task Stop()
	{
		if (CheckAndPrintIsRunning())
		{
			_hostTokenSource.Dispose();
			await _host.StopAsync();
			Console.WriteLine("Alread send cancel to host");
			_host.Dispose();
			_host = null;
			Logger = null;
			_hostTokenSource.Dispose();
			_hostTokenSource = new CancellationTokenSource();
		}
	}

	[Command("exit", Description = "Exit now, if running will send stop")]
	public async Task Exit()
	{
		await Stop();
		System.Environment.Exit(0);
	}

	public static Task Main(string[] args)
	{
		ILoggerFactory factory = LoggerFactory.Create((ILoggingBuilder builder) =>
		{
			builder.ClearProviders();
			builder.AddConsole();
			builder.AddNLog();
		});
		Logger = factory.CreateLogger<Program>();
		return Run(args);
	}

	private static async Task Run(string[] args)
	{
		AddUnhandledExceptionHandler();
		AddProcessExitHandler();
		Env.PrintLogo();
		AppRunner appRunner = new AppRunner<Program>().UseVersionMiddleware().UseTypoSuggestions();
		if (args.Length == 0)
		{
			await ExecuteInput(appRunner);
		}
		else
		{
			await appRunner.RunAsync(args);
		}
		ProgramLifeTokenSource.Token.WaitHandle.WaitOne();
	}

	private static async Task ExecuteInput(AppRunner appRunner)
	{
		CommandLineStringSplitter splitter = new CommandLineStringSplitter();
		while (!ProgramLifeTokenSource.IsCancellationRequested)
		{
			try
			{
				Console.Write("> ");
				string text = Console.ReadLine();
				if (text == null)
				{
					break;
				}
				AnsiConsole.MarkupLine("[gray]The command {" + text + "} output[/]");
				if (!string.IsNullOrWhiteSpace(text))
				{
					await appRunner.RunAsync(splitter.Split(text).ToArray());
				}
			}
			catch (Exception exception)
			{
				AnsiConsole.WriteException(exception);
				break;
			}
		}
	}

	private static void AddProcessExitHandler()
	{
		Console.CancelKeyPress += OnConsoleCancelKeyPress;
		AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			SystemEvents.SessionEnding += OnSystemEventsSessionEnding;
		}
	}

	private static void OnConsoleCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
	{
		Logger?.LogInformation($"Trigger console cancel key {e.SpecialKey} press");
		if (!ProgramLifeTokenSource.IsCancellationRequested)
		{
			OnStop();
			ProgramLifeTokenSource.Cancel();
			e.Cancel = true;
		}
	}

	private static void OnSystemEventsSessionEnding(object sender, SessionEndingEventArgs e)
	{
		Logger?.LogInformation("Trigger system events session ending");
		if (!ProgramLifeTokenSource.IsCancellationRequested)
		{
			OnStop();
			ProgramLifeTokenSource.Cancel();
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				e.Cancel = true;
			}
		}
	}

	private static void OnProcessExit(object? sender, EventArgs e)
	{
		if (!ProgramLifeTokenSource.IsCancellationRequested)
		{
			OnStop();
			ProgramLifeTokenSource.Cancel();
		}
	}

	private static void AddUnhandledExceptionHandler()
	{
		AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
	}

	private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		if (e.ExceptionObject is Exception exception)
		{
			Logger?.LogError(exception, "Unhandled exception");
		}
		else
		{
			Logger?.LogError("Unhandled exception");
		}
	}

	private ProgramResults OnRestore(RestoreOptions options)
	{
		Logger?.LogInformation("Start restore");
		if (!File.Exists(options.ProjectPath))
		{
			Logger?.LogInformation("Project file not found");
			return ProgramResults.ProjectFileNotExist;
		}
		UseStartupProject(options.ProjectPath);
		Task<ProgramResults> task = Task.Run(async () =>
		{
			IProjectFile requiredService = _host.Services.GetRequiredService<IProjectFile>();
			BackupRestoreHelper unpacker = _host.Services.GetRequiredService<BackupRestoreHelper>();
			IProjectUpgradedCache upgradedCache = _host.Services.GetRequiredService<IProjectUpgradedCache>();
			CMS.Project.Project project = await requiredService.GetProjectAsync(options.ProjectPath);
			try
			{
				string[] ids = options.Ids.Split(',');
				UnpackResult unpackResult = await unpacker.UnpackAsync(options.BackupFilePath, overwriteInfo: false, project, _host.Services, UnPackInput.Zip, options.RestoreMode, (string s) => options.All || Enumerable.Contains(ids, s));
				Logger?.LogInformation("Restore project from {0}", options.BackupFilePath);
				if (!unpackResult.AllSucceed)
				{
					return ProgramResults.FailToExecute;
				}
				upgradedCache.Remote(project.Info.Id);
				upgradedCache.SaveCache();
			}
			catch (InvalidDataException exception)
			{
				Logger?.LogError(exception, "Invalid backup file");
				return ProgramResults.AuthExceeded;
			}
			catch (Exception ex)
			{
				Logger?.LogError(ex, ex.Message);
				return ProgramResults.AuthExceeded;
			}
			return ProgramResults.Normal;
		});
		task.ConfigureAwait(continueOnCapturedContext: false).GetAwaiter().GetResult();
		return task.Result;
	}

	private ProgramResults OnRun(RunOptions options, out Task? task)
	{
		task = null;
		if (_host == null || Logger == null)
		{
			throw new ArgumentNullException();
		}
		Logger?.LogInformation("Start running");
		AppEnvironment requiredService = _host.Services.GetRequiredService<AppEnvironment>();
		AppMode appMode = AppMode.Editor;
		if (options.ProjectPath != null)
		{
			if (!File.Exists(options.ProjectPath))
			{
				Logger?.LogError("Use project file: {0} is not exist", options.ProjectPath);
				return ProgramResults.ProjectFileNotExist;
			}
			appMode = AppMode.Vision;
			UseStartupProject(options.ProjectPath);
			CorePlugin.RedirectToRunPage = true;
		}
		requiredService.RunMode = appMode;
		Logger?.LogInformation("Running info: mode -> {0}, sn -> {1}, hash -> {2}", appMode, requiredService.SN, requiredService.InstanceHash);
		runTask = (task = Task.Run(async () =>
		{
			try
			{
				await _host.RunAsync(_hostTokenSource.Token);
			}
			catch (Exception ex)
			{
				Logger?.LogError(ex, "Host RunAsync faulted");
				throw;
			}
		}));
		HostActivity.AppStart(default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Host\\Program.Run.cs", "OnRun", 49);
		Logger?.LogInformation("Start running completed");
		return ProgramResults.Normal;
	}

	private void UseStartupProject(string projectPath)
	{
		Logger?.LogInformation("Use project file: {0}", projectPath);
		IProjectFile requiredService = _host.Services.GetRequiredService<IProjectFile>();
		CMS.Project.Project result = requiredService.GetProjectAsync(projectPath).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		IProjectStorage requiredService2 = _host.Services.GetRequiredService<IProjectStorage>();
		requiredService2.SaveProjectAsync(result.Info.Id, result).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		IProjectRunner requiredService3 = _host.Services.GetRequiredService<IProjectRunner>();
		requiredService3.RunAsync(result).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		Logger?.LogInformation("Run project file completed");
	}

	private static void OnStop()
	{
		Logger?.LogInformation("Stop running");
		try
		{
			if (runTask != null && _host != null)
			{
				IProjectRunner requiredService = _host.Services.GetRequiredService<IProjectRunner>();
				if (requiredService.CurrentState == ProjectState.Started)
				{
					requiredService.StopAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
						.GetResult();
				}
				Logger?.LogInformation("Stop running completed");
				_hostTokenSource?.Cancel();
				runTask.GetAwaiter().GetResult();
				runTask = null;
				_host?.Dispose();
				_host = null;
			}
		}
		catch (Exception exception)
		{
			Logger?.LogWarning(exception, "Caught an exception when stopping");
		}
		HostActivity.AppExit(default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\CMS.Host\\Program.Run.cs", "OnStop", 91);
	}
}
