using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Executors;
using CMS.Unit.ScheduledTask.Executions.Models;
using CMS.Unit.ScheduledTask.Models.Consts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions;

public class TaskExecutor : ITaskExecutor
{
	private static readonly IDictionary<Guid, List<Node>> ActionCache = new ConcurrentDictionary<Guid, List<Node>>();

	private readonly IServiceScopeFactory _scopeFactory;

	private readonly EntryExecutor _entryExecutor;

	private readonly ILogger<TaskExecutor> _logger;

	public List<ActionExecutorTrack> Tracks { get; private set; }

	public TaskExecutor(IServiceScopeFactory scopeFactory, EntryExecutor entryExecutor, ILogger<TaskExecutor> logger)
	{
		_scopeFactory = scopeFactory;
		_entryExecutor = entryExecutor;
		_logger = logger;
	}

	public static void ClearCache()
	{
		ActionExecutorBase.TableCache.Clear();
		ActionCache.Clear();
	}

	public async Task ExecuteAsync(Guid taskId, string actionDsl)
	{
		if (!ActionCache.TryGetValue(taskId, out List<Node> value))
		{
			value = ResolveNodes(actionDsl);
			ActionCache[taskId] = value;
		}
		try
		{
			using (_scopeFactory.CreateScope())
			{
				_entryExecutor.Clear();
				foreach (Node item in value)
				{
					await _entryExecutor.ExecuteAsync(item);
				}
			}
		}
		finally
		{
			Tracks = _entryExecutor.GetTracks();
		}
	}

	Task ITaskExecutor.ExecuteAsync(Guid taskId, string actionDsl)
	{
		return ExecuteAsync(taskId, actionDsl);
	}

	private List<Node> ResolveNodes(string actionDsl)
	{
		List<Node> list;
		try
		{
			list = JsonSerializer.Deserialize<List<Node>>(actionDsl, PluginConsts.CamelCaseJsonSerializerOptions);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "解析ActionDSL失败：{Dsl}", actionDsl);
			throw;
		}
		if (list == null || list.Count == 0)
		{
			throw new ArgumentException("解析ActionDSL失败：{Dsl}", actionDsl);
		}
		return list;
	}
}
