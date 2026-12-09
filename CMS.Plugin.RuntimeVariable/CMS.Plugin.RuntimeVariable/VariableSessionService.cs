using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.RuntimeValue.SIOT;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.RuntimeVariable;

public class VariableSessionService : IVariableSessionService, IDisposable
{
	private readonly Dictionary<string, SiotTagConfig> _dynamicVariables = new Dictionary<string, SiotTagConfig>();

	private readonly Dictionary<SessionIdentity, (string, List<string>)> _dynamicViewVariables = new Dictionary<SessionIdentity, (string, List<string>)>();

	private readonly ConcurrentDictionary<SessionIdentity, Dictionary<string, SiotTagConfig>> _dynamicSessionVariables = new ConcurrentDictionary<SessionIdentity, Dictionary<string, SiotTagConfig>>();

	private readonly ConcurrentDictionary<SessionIdentity, DateTime> _heartbeatTimestamps = new ConcurrentDictionary<SessionIdentity, DateTime>();

	private readonly Dictionary<string, SiotTagConfig> _waitToClearSessionVariables = new Dictionary<string, SiotTagConfig>();

	private readonly List<string> _lastStartDeviceIds = new List<string>();

	private readonly TimeSpan _timeout = TimeSpan.FromMinutes(5.0);

	private readonly IVariableTypeDeterminer _typeDeterminer;

	private readonly IVariableDataCache _variableDataCache;

	private readonly Timer _timer;

	private readonly ILogger _logger;

	private readonly ISiotClient _siotApi;

	private readonly SIOTRunner _siotRunner;

	private readonly IServiceScopeFactory _scopeFactory;

	private readonly SemaphoreSlim _sendLockSlim = new SemaphoreSlim(1, 1);

	private volatile int _reloadRequested;

	private volatile bool _reloadInProgress;

	private static readonly Regex TokenRegexInstance = new Regex("\"(?:\\\\.|[^])*?\"|'(?:\\\\.|[^])*?'|`(?:\\\\.|[^])*?`|\\/\\/(?:.)*|\\/\\*(?:[^])*?\\*\\/|(?:\\.\\s*)?(?:[^`~!@#%^&*()\\-=+\\[{}\\];:'\"\\\\|,<.>/?\\s])+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex ExcludeRegexInstance = new Regex("[\"'`./]", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public VariableSessionService(ILogger<VariableSessionService> logger, ISiotClient siotApi, IConfiguration configuration, SIOTRunner siotRunner, IVariableDataCache variableDataCache, IVariableTypeDeterminer typeDeterminer, IServiceScopeFactory scopeFactory)
	{
		_logger = logger;
		_siotApi = siotApi;
		_siotRunner = siotRunner;
		_variableDataCache = variableDataCache;
		_typeDeterminer = typeDeterminer;
		_scopeFactory = scopeFactory;
		_timeout = ((int.TryParse(configuration["RuntimeVariable:Timeout"], out var result) && result >= 120) ? TimeSpan.FromSeconds(result) : _timeout);
		_timer = new Timer(CheckSessionTimeouts, null, TimeSpan.Zero, TimeSpan.FromSeconds(30.0));
		SiotCollectState.OnCollectStarted += ReloadSession;
	}

	public void Reload(IServiceProvider serviceProvider)
	{
		_dynamicVariables.Clear();
		_dynamicViewVariables.Clear();
		_dynamicSessionVariables.Clear();
		_lastStartDeviceIds.Clear();
		if (_siotRunner.DynamicVariables == null)
		{
			return;
		}
		foreach (SiotTagConfig dynamicVariable in _siotRunner.DynamicVariables)
		{
			_dynamicVariables[dynamicVariable.Name] = dynamicVariable;
		}
	}

	private async void ReloadSession()
	{
		try
		{
			if (_heartbeatTimestamps.IsEmpty)
			{
				return;
			}
			foreach (var (sessionIdentity2, _) in _heartbeatTimestamps)
			{
				bool flag = await HandleSessionInitAsync(sessionIdentity2);
				_logger.LogInformation("Session {connectionId} init result: {result}", sessionIdentity2, flag);
			}
			RequestReloadDynamicVariables();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "ReloadSession error: {error}", ex.Message);
		}
	}

	public async void Stop()
	{
		try
		{
			if (_lastStartDeviceIds.Count > 0)
			{
				SiotCodeResult siotCodeResult = await _siotApi.StopDynamicCollectAsync(_lastStartDeviceIds);
				if (_logger.IsEnabled(LogLevel.Information))
				{
					_logger.LogInformation("Reload dynamic variables: stop {deviceIds}, {result}", JsonSerializer.Serialize(_lastStartDeviceIds), siotCodeResult);
				}
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error stopping dynamic variables: {message}", ex.Message);
		}
	}

	private async Task ReloadDynamicVariablesAsync()
	{
		await _sendLockSlim.WaitAsync();
		try
		{
			List<SiotTagConfig> variables = (from x in _dynamicSessionVariables.SelectMany((KeyValuePair<SessionIdentity, Dictionary<string, SiotTagConfig>> x) => x.Value).DistinctBy((KeyValuePair<string, SiotTagConfig> x) => x.Key)
				select x.Value).ToList();
			List<string> devices = variables.Select((SiotTagConfig x) => x.DeviceId.ToString()).Distinct().ToList();
			List<string> needStopDeviceIds = _lastStartDeviceIds.Except(devices).ToList();
			if (needStopDeviceIds.Count > 0)
			{
				SiotCodeResult siotCodeResult = await _siotApi.StopDynamicCollectAsync(needStopDeviceIds);
				_logger.LogInformation("Reload dynamic variables: stop {deviceIds}, {result}", JsonSerializer.Serialize(needStopDeviceIds), siotCodeResult);
			}
			Dictionary<string, List<string>> devices2 = (from x in variables
				group x by x.DeviceId.ToString()).ToDictionary((IGrouping<string, SiotTagConfig> g) => g.Key, (IGrouping<string, SiotTagConfig> g) => g.Select((SiotTagConfig x) => x.Name).ToList());
			SiotCodeResult siotCodeResult2 = await _siotApi.StartDynamicCollectPartialAsync(devices2);
			if (_logger.IsEnabled(LogLevel.Information))
			{
				_logger.LogInformation("Reload dynamic variables: update {deviceIds}, {result}", JsonSerializer.Serialize(devices), siotCodeResult2);
			}
			_lastStartDeviceIds.Clear();
			_lastStartDeviceIds.AddRange(devices);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error reloading dynamic variables: {message}", ex.Message);
		}
		finally
		{
			_sendLockSlim.Release();
		}
	}

	private void RequestReloadDynamicVariables()
	{
		Interlocked.Exchange(ref _reloadRequested, 1);
		if (_reloadInProgress || Interlocked.CompareExchange(ref _reloadRequested, 0, 1) != 1)
		{
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				_reloadInProgress = true;
				do
				{
					await ReloadDynamicVariablesAsync();
				}
				while (Interlocked.Exchange(ref _reloadRequested, 0) == 1);
			}
			finally
			{
				_reloadInProgress = false;
			}
		});
	}

	public async Task<VariableSessionStatus> HeartbeatAsync(SessionIdentity sessionIdentity)
	{
		DateTime time = DateTime.UtcNow;
		if (!_heartbeatTimestamps.ContainsKey(sessionIdentity))
		{
			bool flag = await HandleSessionInitAsync(sessionIdentity);
			_logger.LogInformation("Session {connectionId} init result: {result}", sessionIdentity, flag);
			RequestReloadDynamicVariables();
		}
		_heartbeatTimestamps[sessionIdentity] = time;
		return new VariableSessionStatus
		{
			IsActive = true,
			LastHeartbeat = time
		};
	}

	public async Task<VariableSessionStatus> HeartbeatAsync(SessionIdentity sessionIdentity, IList<string> variables)
	{
		DateTime time = DateTime.UtcNow;
		if (await HandleSessionInitAsync(sessionIdentity, variables))
		{
			RequestReloadDynamicVariables();
		}
		_heartbeatTimestamps[sessionIdentity] = time;
		return new VariableSessionStatus
		{
			IsActive = true,
			LastHeartbeat = time
		};
	}

	private async void CheckSessionTimeouts(object? state)
	{
		if (_heartbeatTimestamps.IsEmpty)
		{
			return;
		}
		bool flag = false;
		foreach (var (sessionIdentity2, dateTime2) in _heartbeatTimestamps)
		{
			if (!(DateTime.UtcNow - dateTime2 <= _timeout))
			{
				await HandleSessionTimeoutAsync(sessionIdentity2);
				flag = true;
			}
		}
		if (flag)
		{
			RequestReloadDynamicVariables();
			ClearSessionVariables();
		}
	}

	private async Task<bool> HandleSessionInitAsync(SessionIdentity sessionIdentity)
	{
		if (_dynamicVariables.Count == 0)
		{
			return true;
		}
		try
		{
			List<string> list = sessionIdentity.Type switch
			{
				SessionType.Debug => await GetRelatedDynamicVariablesFromTunnel(sessionIdentity), 
				SessionType.View => await GetRelatedDynamicVariablesFromView(sessionIdentity), 
				_ => throw new NotSupportedException(), 
			};
			if (list.Count == 0)
			{
				_logger.LogInformation("Session {connectionId} dynamic variables: empty", sessionIdentity);
				return true;
			}
			_dynamicSessionVariables[sessionIdentity] = list.ToDictionary((string x) => x, (string x) => _dynamicVariables[x]);
			if (_logger.IsEnabled(LogLevel.Information))
			{
				_logger.LogInformation("Session {connectionId} dynamic variables: {dynamicVars}", sessionIdentity, JsonSerializer.Serialize(list));
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error initializing session: {message}", ex.Message);
			return false;
		}
		_logger.LogInformation("Session {ConnectionId} initialized", sessionIdentity);
		return true;
	}

	private Task<bool> HandleSessionInitAsync(SessionIdentity sessionIdentity, IList<string> variables)
	{
		if (_dynamicVariables.Count == 0)
		{
			return Task.FromResult(result: false);
		}
		try
		{
			List<string> list = variables.Intersect(_dynamicVariables.Keys).ToList();
			if (list.Count == 0)
			{
				_logger.LogInformation("Session {connectionId} dynamic variables: empty", sessionIdentity);
				bool flag = _dynamicSessionVariables.ContainsKey(sessionIdentity);
				if (flag)
				{
					_dynamicSessionVariables.TryRemove(sessionIdentity, out Dictionary<string, SiotTagConfig> _);
				}
				return Task.FromResult(flag);
			}
			Dictionary<string, SiotTagConfig> dictionary = list.ToDictionary((string x) => x, (string x) => _dynamicVariables[x]);
			bool flag2 = false;
			if (_dynamicSessionVariables.TryGetValue(sessionIdentity, out Dictionary<string, SiotTagConfig> value2))
			{
				if (value2.Count != dictionary.Count || !value2.Keys.SequenceEqual(dictionary.Keys))
				{
					flag2 = true;
				}
			}
			else
			{
				flag2 = true;
			}
			_dynamicSessionVariables[sessionIdentity] = dictionary;
			if (_logger.IsEnabled(LogLevel.Information))
			{
				_logger.LogInformation("Session {connectionId} dynamic variables: {dynamicVars}, hasChange: {hasChange}", sessionIdentity, JsonSerializer.Serialize(list), flag2);
			}
			return Task.FromResult(flag2);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error initializing session with variables: {message}", ex.Message);
			return Task.FromResult(result: false);
		}
	}

	private Task HandleSessionTimeoutAsync(SessionIdentity sessionIdentity)
	{
		_heartbeatTimestamps.TryRemove(sessionIdentity, out var _);
		if (_dynamicSessionVariables.TryRemove(sessionIdentity, out Dictionary<string, SiotTagConfig> value2))
		{
			foreach (KeyValuePair<string, SiotTagConfig> item in value2)
			{
				_waitToClearSessionVariables[item.Key] = item.Value;
			}
		}
		_logger.LogInformation("Session {ConnectionId} timeout", sessionIdentity);
		return Task.CompletedTask;
	}

	private void ClearSessionVariables()
	{
		if (_waitToClearSessionVariables.Count == 0)
		{
			return;
		}
		List<string> second = (from x in _dynamicSessionVariables.SelectMany((KeyValuePair<SessionIdentity, Dictionary<string, SiotTagConfig>> x) => x.Value)
			select x.Key).Distinct().ToList();
		try
		{
			List<string> list = _waitToClearSessionVariables.Keys.Except(second).ToList();
			if (list.Count > 0)
			{
				DateTime now = DateTime.Now;
				IVariableAdapter adapterByName = _typeDeterminer.GetAdapterByName("siot");
				Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
				foreach (string item in list)
				{
					dictionary[item] = new VariableValue
					{
						CollectStatus = false,
						DataQuality = DataQuality.DeviceDisconnect,
						Mode = ReadWriteMode.ReadWrite,
						UpdateTime = now,
						Tag = adapterByName?.GetTag(item),
						Value = null
					};
				}
				_variableDataCache.WriteAndNotify(dictionary, adapterByName, now);
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Clear session variables error");
		}
		_waitToClearSessionVariables.Clear();
	}

	public void Dispose()
	{
		_timer.Dispose();
		_sendLockSlim.Dispose();
		GC.SuppressFinalize(this);
	}

	private async Task<List<string>> GetRelatedDynamicVariablesFromTunnel(SessionIdentity sessionIdentity)
	{
		using IServiceScope scope = _scopeFactory.CreateScope();
		IVariableQueryService requiredService = scope.ServiceProvider.GetRequiredService<IVariableQueryService>();
		List<string> result = new List<string>();
		if (!sessionIdentity.TunnelId.HasValue)
		{
			return result;
		}
		VarTag[] source = await requiredService.FindTagListAsync(sessionIdentity.TunnelId, sessionIdentity.GroupId);
		return _dynamicVariables.Keys.Intersect(source.Select((VarTag x) => x.Name)).ToList();
	}

	private async Task<List<string>> GetRelatedDynamicVariablesFromView(SessionIdentity sessionIdentity)
	{
		using IServiceScope scope = _scopeFactory.CreateScope();
		IViewInfoRepository requiredService = scope.ServiceProvider.GetRequiredService<IViewInfoRepository>();
		List<string> viewVars = new List<string>();
		if (!sessionIdentity.ViewId.HasValue)
		{
			return viewVars;
		}
		ViewInfo viewInfo = await requiredService.FindAsync(sessionIdentity.ViewId);
		if (viewInfo == null || string.IsNullOrWhiteSpace(viewInfo.Content))
		{
			return viewVars;
		}
		string text = GenerateHash(viewInfo.Content);
		if (_dynamicViewVariables.TryGetValue(sessionIdentity, out (string, List<string>) value) && value.Item1 == text)
		{
			return value.Item2;
		}
		JsonElement rootElement = JsonDocument.Parse(viewInfo.Content).RootElement;
		HashSet<string> targetPropertyValues = new HashSet<string>();
		RecursiveSearchJsonElement(rootElement, ref targetPropertyValues);
		viewVars.AddRange(targetPropertyValues.SelectMany(GetVars));
		viewVars = _dynamicVariables.Keys.Intersect(viewVars.Distinct()).ToList();
		List<string> results = new List<string>();
		RecursionAddRelatedDynamicVariables(viewVars, ref results);
		_dynamicViewVariables[sessionIdentity] = (text, results);
		return results;
	}

	private void RecursionAddRelatedDynamicVariables(List<string> vars, ref List<string> results)
	{
		foreach (string var in vars)
		{
			VariableInfo tag = _typeDeterminer.GetTag(var);
			if (tag == null)
			{
				continue;
			}
			switch (tag.Type)
			{
			case VariableType.IO:
				results.Add(var);
				break;
			case VariableType.Mapping:
			{
				MappingVariableConfig config2 = tag.GetConfig<MappingVariableConfig>();
				if (config2 != null && _dynamicVariables.ContainsKey(config2.MappingVariable))
				{
					results.Add(config2.MappingVariable);
				}
				break;
			}
			case VariableType.Expression:
			{
				ExpressionVariableConfig config = tag.GetConfig<ExpressionVariableConfig>();
				if (config != null && !string.IsNullOrWhiteSpace(config.Expression))
				{
					RecursionAddRelatedDynamicVariables(GetVars(config.Expression), ref results);
				}
				break;
			}
			}
		}
	}

	private static void RecursiveSearchJsonElement(JsonElement element, ref HashSet<string> targetPropertyValues, string? targetPropertyName = null)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.Object:
		{
			foreach (JsonProperty item in element.EnumerateObject())
			{
				if ((string.IsNullOrWhiteSpace(targetPropertyName) || item.Name == targetPropertyName) && item.Value.ValueKind == JsonValueKind.String)
				{
					string text = item.Value.GetString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						targetPropertyValues.Add(text);
					}
				}
				else
				{
					RecursiveSearchJsonElement(item.Value, ref targetPropertyValues, targetPropertyName);
				}
			}
			break;
		}
		case JsonValueKind.Array:
		{
			foreach (JsonElement item2 in element.EnumerateArray())
			{
				RecursiveSearchJsonElement(item2, ref targetPropertyValues, targetPropertyName);
			}
			break;
		}
		}
	}

	private static List<string> GetVars(string value)
	{
		return (from m in TokenRegexInstance.Matches(value)
			where !ExcludeRegexInstance.IsMatch(m.Value)
			select m.Value).ToList().Distinct().ToList();
	}

	private static string GenerateHash(string input)
	{
		return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(input)));
	}
}
