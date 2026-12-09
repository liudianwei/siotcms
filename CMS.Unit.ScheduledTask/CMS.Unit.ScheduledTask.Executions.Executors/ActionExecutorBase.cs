using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using Newtonsoft.Json;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public abstract class ActionExecutorBase : IActionExecutor
{
	internal static readonly IDictionary<Guid, FilingTable?> TableCache = new ConcurrentDictionary<Guid, FilingTable>();

	private Dictionary<string, object>? _privateDic;

	protected ActionExecutorTrack? Track => Tracks.LastOrDefault();

	public List<ActionExecutorTrack> Tracks { get; set; } = new List<ActionExecutorTrack>();

	public List<IActionExecutor> Childrens { get; set; } = new List<IActionExecutor>();

	public IActionExecutor? Parent { get; set; }

	public async Task ExecuteAsync(Node node)
	{
		try
		{
			await ExecuteInternalAsync(node);
		}
		catch (ExecutorException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			Track?.SetException(ex2.Message);
			throw new ExecutorException(ex2.Message, ex2);
		}
		finally
		{
			Track?.End();
		}
	}

	protected abstract Task ExecuteInternalAsync(Node node);

	protected void AppendContext(string key, object value)
	{
		ActionExecutorTrack actionExecutorTrack = Tracks.LastOrDefault();
		if (actionExecutorTrack != null)
		{
			actionExecutorTrack.Context[key] = value;
		}
	}

	protected ActionExecutorTrack AppendNewTrack(string title, int type = 0)
	{
		ActionExecutorTrack actionExecutorTrack = Tracks.LastOrDefault();
		if (actionExecutorTrack != null)
		{
			actionExecutorTrack?.End();
		}
		ActionExecutorTrack actionExecutorTrack2 = new ActionExecutorTrack(title, type);
		Tracks.Add(actionExecutorTrack2);
		return actionExecutorTrack2;
	}

	protected string? SerializeObject(object? obj)
	{
		if (obj == null)
		{
			return null;
		}
		return JsonConvert.SerializeObject(obj, new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		});
	}

	protected async Task<FilingTable?> GetOrAddAsync(IFilingTableService filingTableService, string tableId)
	{
		FilingTable value = null;
		if (Guid.TryParse(tableId, out var result) && !TableCache.TryGetValue(result, out value))
		{
			Guid key = result;
			FilingTable filingTable = await filingTableService.GetFilingTableAsync(Guid.Parse(tableId));
			value = (TableCache[key] = filingTable);
		}
		return value;
	}

	protected static string GetDescription(Enum val)
	{
		Attribute customAttribute = Attribute.GetCustomAttribute(val.GetType().GetField(val.ToString()), typeof(DescriptionAttribute));
		if (customAttribute == null)
		{
			return val.ToString();
		}
		return ((DescriptionAttribute)customAttribute).Description;
	}
}
