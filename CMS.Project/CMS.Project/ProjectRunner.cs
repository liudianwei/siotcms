using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Environment;
using CMS.Project.Abstractions;
using CMS.Project.Event;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Project;

public class ProjectRunner : IProjectRunner, IProjectServiceRunner
{
	private readonly ProjectOptions _options;

	private readonly IMediator _mediator;

	private readonly IProjectFile _projectFile;

	private readonly IProjectUpgradedCache _projectUpgradedCache;

	private readonly IEnumerable<IProjectService> _projectServices;

	private readonly IEnumerable<IProjectServiceValidator> _projectServiceValidators;

	private readonly IEnumerable<IProjectRuntimeMigrator> _projectRuntimeMigrators;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	private readonly ILogger _logger;

	private readonly SemaphoreSlim _currentStateLocker;

	private ProjectState _currentState;

	public Project? Current { get; private set; }

	public ProjectState CurrentState
	{
		get
		{
			return _currentState;
		}
		private set
		{
			_currentState = value;
			CurrentStateChanged?.Invoke(value);
		}
	}

	public IReadOnlyCollection<IProjectService> Services => _projectServices.ToArray();

	public event Action<ProjectState>? CurrentStateChanged;

	public event Action<string, ProjectServiceState>? ServiceStateChanged;

	public ProjectRunner(IMediator mediator, IProjectFile projectFile, IEnumerable<IProjectService> projectServices, IEnumerable<IProjectRuntimeMigrator> projectRuntimeMigrators, IServiceScopeFactory serviceScopeFactory, IOptions<ProjectOptions> options, ILogger<ProjectRunner> logger, AppEnvironment appEnvironment, IProjectUpgradedCache projectUpgradedCache, IEnumerable<IProjectServiceValidator> projectServiceValidators)
	{
		_mediator = mediator;
		_projectFile = projectFile;
		_projectServices = projectServices;
		_projectServiceValidators = projectServiceValidators;
		_projectRuntimeMigrators = projectRuntimeMigrators;
		_serviceScopeFactory = serviceScopeFactory;
		_options = options.Value;
		_logger = logger;
		_currentStateLocker = new SemaphoreSlim(1, 1);
		_projectUpgradedCache = projectUpgradedCache;
	}

	public async Task RunAsync(Project project, bool upgrade = true, bool force = false)
	{
		await _currentStateLocker.WaitAsync();
		try
		{
			if (force || Current == null || !(project.Info.Id == Current.Info.Id) || !(project.FilePath == Current.FilePath) || CurrentState != ProjectState.Started)
			{
				await StopCoreAsync();
				Current = project;
				if (upgrade)
				{
					await UpgradeAsync(project);
				}
				await StartCoreAsync();
			}
		}
		finally
		{
			_currentStateLocker.Release();
		}
	}

	public async Task StartAsync()
	{
		await _currentStateLocker.WaitAsync();
		try
		{
			await StartCoreAsync();
		}
		catch (Exception)
		{
			_currentStateLocker.Release();
		}
	}

	public async Task StopAsync()
	{
		await _currentStateLocker.WaitAsync();
		try
		{
			await StopCoreAsync();
		}
		finally
		{
			_currentStateLocker.Release();
		}
	}

	private async Task StartCoreAsync()
	{
		if (Current != null)
		{
			if (_options.ProjectRunWithService)
			{
				await StartServiceAsync();
			}
			CurrentState = ProjectState.Started;
			await _mediator.Publish(new ProjectStartedEvent());
		}
	}

	private async Task StopCoreAsync()
	{
		if (Current != null)
		{
			await StopServiceAsync();
			CurrentState = ProjectState.Stopped;
			await _mediator.Publish(new ProjectStoppedEvent());
		}
	}

	private async Task UpgradeAsync(Project project)
	{
		if (_projectUpgradedCache.IsUpgraded(project))
		{
			return;
		}
		CurrentState = ProjectState.Migrating;
		await _mediator.Publish(new ProjectMigratingEvent(ProjectInfo.CopyInfo(project.Info)));
		await _projectFile.UpgradeAsync(project.FilePath);
		await _projectFile.UpdateProjectInfoAsync(project.FilePath, ProjectInfo.UpdateInfo(project.Info));
		await ExecuteInProjectContextAsync((IServiceProvider serviceProvider) =>
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			foreach (IProjectRuntimeMigrator projectRuntimeMigrator in _projectRuntimeMigrators)
			{
				projectRuntimeMigrator.UpgradeAsync(project, serviceProvider).GetAwaiter().GetResult();
				stopwatch.Stop();
				_logger.LogInformation($"升级迁移:{projectRuntimeMigrator.GetType().FullName}模块耗时: {stopwatch.ElapsedMilliseconds} ms");
				stopwatch.Restart();
			}
		});
		_projectUpgradedCache.AddOrUpdate(project);
		_projectUpgradedCache.SaveCache();
	}

	public Task<ProjectServiceState?> GetServiceState(string key)
	{
		IProjectService projectService = _projectServices.FirstOrDefault((IProjectService x) => x.Key == key);
		if (projectService == null)
		{
			return Task.FromResult<ProjectServiceState?>(null);
		}
		return Task.FromResult((ProjectServiceState?)projectService.State);
	}

	public async Task<(bool, string?)> StartServiceAsync(string? key = null)
	{
		if (Current == null)
		{
			return (false, "不存在运行工程");
		}
		IEnumerable<IProjectService> services = _projectServices;
		if (key != null)
		{
			services = services.Where((IProjectService p) => p.Key == key);
		}
		if (services.Count() == 0)
		{
			return (false, "不存在此服务");
		}
		bool result = true;
		string message = null;
		await ExecuteInProjectContextAsync((IServiceProvider serviceProvider) =>
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			foreach (IProjectService item in services.OrderByDescending((IProjectService x) => x.Priority))
			{
				try
				{
					if (item.State == ProjectServiceState.Stopped)
					{
						(bool, string) tuple = VerifyStartService(item, serviceProvider);
						if (tuple.Item1)
						{
							ServiceStateChanged?.Invoke(item.Key, item.State);
							_logger.LogInformation($"Start service:{item.Key}<{item.Description}> completed");
						}
						else
						{
							_logger.LogWarning($"Start service:{item.Key}<{item.Description}> skipped, {tuple.Item2}");
						}
						goto IL_01b6;
					}
				}
				catch (Exception ex)
				{
					result = false;
					message = "Start service:" + item.Key + " failed, " + ex.Message;
					_logger.LogError(ex, message);
					break;
				}
				continue;
				IL_01b6:
				stopwatch.Stop();
				_logger.LogInformation($"Start service:{item.Key}<{item.Description}> used {stopwatch.ElapsedMilliseconds}ms");
				stopwatch.Restart();
			}
		});
		return (result, message);
	}

	public async Task<(bool, string?)> StopServiceAsync(string? key = null)
	{
		if (Current == null)
		{
			return (false, "不存在运行工程");
		}
		IEnumerable<IProjectService> services = _projectServices;
		if (key != null)
		{
			services = services.Where((IProjectService p) => p.Key == key);
		}
		if (services.Count() == 0)
		{
			return (false, "不存在此服务");
		}
		bool result = true;
		string message = null;
		await ExecuteInProjectContextAsync((IServiceProvider serviceProvider) =>
		{
			foreach (IProjectService item in services.OrderBy((IProjectService x) => x.Priority))
			{
				try
				{
					if (item.State != ProjectServiceState.Stopped)
					{
						item.StopAsync(serviceProvider).GetAwaiter().GetResult();
						ServiceStateChanged?.Invoke(item.Key, item.State);
						_logger.LogInformation($"Stop service:{item.Key}<{item.Description}> completed");
					}
				}
				catch (Exception ex)
				{
					result = false;
					message = ex.Message;
					_logger.LogError(ex, "Stop service:" + item.Key + " failed");
					break;
				}
			}
		});
		return (result, message);
	}

	public async Task<(bool, string?)> ReloadServiceAsync(string? key = null, bool onlyWhenStarted = true)
	{
		if (Current == null)
		{
			return (false, "不存在运行工程");
		}
		IEnumerable<IProjectService> services = _projectServices;
		if (key != null)
		{
			services = services.Where((IProjectService p) => p.Key == key);
		}
		if (services.Count() == 0)
		{
			return (false, "不存在此服务");
		}
		bool result = true;
		string message = null;
		await ExecuteInProjectContextAsync((IServiceProvider serviceProvider) =>
		{
			foreach (IProjectService item in services.OrderBy((IProjectService x) => x.Priority))
			{
				try
				{
					if (!onlyWhenStarted || item.State == ProjectServiceState.Started)
					{
						if (item.State != ProjectServiceState.Stopped)
						{
							item.StopAsync(serviceProvider).GetAwaiter().GetResult();
							ServiceStateChanged?.Invoke(item.Key, item.State);
						}
						(bool, string) tuple = VerifyStartService(item, serviceProvider);
						if (tuple.Item1)
						{
							ServiceStateChanged?.Invoke(item.Key, item.State);
							_logger.LogInformation($"Reload service:{item.Key}<{item.Description}> completed");
						}
						else
						{
							_logger.LogWarning($"Reload service:{item.Key}<{item.Description}> skipped, {tuple.Item2}");
						}
					}
				}
				catch (Exception ex)
				{
					result = false;
					message = "Start service:" + item.Key + " failed, " + ex.Message;
					_logger.LogError(ex, message);
					break;
				}
			}
		});
		return (result, message);
	}

	private (bool, string?) VerifyStartService(IProjectService service, IServiceProvider serviceProvider)
	{
		(bool, string)[] array = _projectServiceValidators.Select((IProjectServiceValidator x) => x.VerifyService(serviceProvider, service)).ToArray();
		if (array.Length == 0 || array.All(((bool Pass, string Message) x) => x.Pass))
		{
			service.StartAsync(serviceProvider).GetAwaiter().GetResult();
			return (true, null);
		}
		return (false, string.Join(System.Environment.NewLine, array.Where(((bool Pass, string Message) x) => !x.Pass).Select(((bool Pass, string Message) x) => x.Message)));
	}

	private Task ExecuteInProjectContextAsync(Action<IServiceProvider> action)
	{
		using (IServiceScope serviceScope = _serviceScopeFactory.CreateScope())
		{
			serviceScope.ServiceProvider.GetRequiredService<IProjectContext>().Project = Current;
			action(serviceScope.ServiceProvider);
		}
		return Task.CompletedTask;
	}
}
