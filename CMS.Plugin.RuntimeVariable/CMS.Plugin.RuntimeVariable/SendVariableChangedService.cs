using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Plugin.RuntimeVariable.Hubs;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

/// <summary>
/// VariablesHub变量推送
/// </summary>
public class SendVariableChangedService
{
	private readonly IHubContext<VariablesHub> _hubContext;

	private readonly SendVariableChangedCache _variableSendCache;

	private readonly IVariableDataCachePool _variableDataCachePool;

	private readonly ILogger _logger;

	private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

	public SendVariableChangedService(IHubContext<VariablesHub> hubContext, SendVariableChangedCache variableSendCache, ILogger<SendVariableChangedHostedService> logger, IVariableDataCachePool variableDataCachePool)
	{
		_hubContext = hubContext;
		_variableSendCache = variableSendCache;
		_logger = logger;
		_variableDataCachePool = variableDataCachePool;
	}

	/// <summary>
	/// 推送初始值
	/// </summary>
	public async Task SendInitValuesAsync(IEnumerable<VariableInfo> tags, string? clientId = null, string? connectionId = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 1;
		try
		{
			Dictionary<string, VariableHubInitValue> data = GetInitValues(tags, clientId);
			if (clientId == null)
			{
				IEnumerable<string> connectionIds = _variableSendCache.ClientConnections.SelectMany((KeyValuePair<string, HashSet<string>> x) => x.Value);
				await _hubContext.Clients.Clients(connectionIds).SendAsync("variablesChange", data, cancellationToken);
				_logger.LogInformation("Send {count} init variables to all clients", data.Count);
			}
			else if (connectionId != null)
			{
				await _hubContext.Clients.Client(connectionId).SendAsync("variablesChange", data, cancellationToken);
				_logger.LogInformation("Send {count} init variables to client {clientId}, connection {connectionId}", data.Count, clientId, connectionId);
			}
		}
		catch (Exception exception)
		{
			_logger?.LogError(exception, "Fail to push variables changed");
		}
	}

	/// <summary>
	/// 推送变更值
	/// </summary>
	public async Task SendChangedValuesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		await _variableSendCache.LockSlim.WaitAsync(cancellationToken);
		try
		{
			Dictionary<string, List<TagChangedEventArgs>> sends = _variableSendCache.Sends;
			_variableSendCache.Sends = new Dictionary<string, List<TagChangedEventArgs>>();
			foreach (KeyValuePair<string, List<TagChangedEventArgs>> groupEvents in sends)
			{
				Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
				HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
				for (int i = 0; i < groupEvents.Value.Count; i++)
				{
					TagChangedEventArgs e = groupEvents.Value[i];
					string text = e.TraceId?.ToString();
					if (string.IsNullOrEmpty(text))
					{
						text = "<empty>";
					}
					hashSet.Add(text);
					int count = e.Changeds.Count;
					for (int j = 0; j < count; j++)
					{
						TagValueChanged tagValueChanged = e.Changeds[j];
						dictionary[tagValueChanged.Name] = tagValueChanged.New;
					}
				}
				if (dictionary.Count == 0)
				{
					continue;
				}
				Dictionary<string, VariableHubValue> data = dictionary.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => GetVariableHubValue(x.Key, x.Value));
				string pushedTraceIds = string.Join(",", hashSet);
				if (groupEvents.Key == "default")
				{
					IEnumerable<string> connectionIds = _variableSendCache.ClientConnections.SelectMany((KeyValuePair<string, HashSet<string>> x) => x.Value);
					await _hubContext.Clients.Clients(connectionIds).SendAsync("variablesChange", data, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					_logger.LogInformation("Push {count} changed variables to all clients, traceIds={traceIds}", data.Count, pushedTraceIds);
					continue;
				}
				if (_variableSendCache.ClientConnections.TryGetValue(groupEvents.Key, out HashSet<string> connectionIds2))
				{
					await _hubContext.Clients.Clients(connectionIds2).SendAsync("variablesChange", data, cancellationToken);
					_logger.LogInformation("Push {count} changed variables to client {clientId}, connections {connectionCount}, traceIds={traceIds}", data.Count, groupEvents.Key, connectionIds2.Count, pushedTraceIds);
				}
				connectionIds2 = null;
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Fail to push variables changed");
		}
		finally
		{
			_variableSendCache.LockSlim.Release();
		}
	}

	private Dictionary<string, VariableHubInitValue> GetInitValues(IEnumerable<VariableInfo> tags, string? clientId = null)
	{
		Dictionary<string, VariableHubInitValue> dictionary = new Dictionary<string, VariableHubInitValue>(tags.Count());
		try
		{
			IVariableDataCache variableDataCache = _variableDataCachePool.Default;
			IVariableDataCache variableDataCache2 = null;
			if (clientId != null)
			{
				variableDataCache2 = _variableDataCachePool.GetDataCache(clientId);
			}
			foreach (VariableInfo tag in tags)
			{
				IVariableDataCache variableDataCache3 = ((tag.ScopeType == VariableScopeType.Server) ? variableDataCache : variableDataCache2);
				if (variableDataCache3 != null)
				{
					IVariableValue valueOrDefault = variableDataCache3.Raws.GetValueOrDefault(tag.Name);
					dictionary[tag.Name] = new VariableHubInitValue
					{
						Id = tag.Id,
						Name = tag.Name,
						Type = VariableDataTypeConverter.ToTypeIndex(tag.DataType),
						TypeName = VariableDataTypeConverter.ToTypeString(tag.DataType),
						TunnelType = tag.Type,
						Config = tag.Config,
						Description = tag.Description,
						CollectStatus = valueOrDefault?.CollectStatus,
						Value = tag.ToDisplayObject(valueOrDefault?.Value),
						DataQuality = valueOrDefault?.DataQuality,
						UpdateTime = valueOrDefault?.UpdateTime?.ToString("yyyy-MM-dd HH:mm:ss")
					};
				}
			}
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, ex.Message);
		}
		return dictionary;
	}

	private VariableHubValue GetVariableHubValue(string name, IVariableValue? value)
	{
		return new VariableHubValue
		{
			Name = name,
			CollectStatus = (value?.CollectStatus ?? false),
			Value = (value?.Tag?.ToDisplayObject(value.Value) ?? value?.Value),
			DataQuality = (value?.DataQuality ?? DataQuality.DeviceDisconnect),
			UpdateTime = value?.UpdateTime?.ToString("yyyy-MM-dd HH:mm:ss")
		};
	}
}
