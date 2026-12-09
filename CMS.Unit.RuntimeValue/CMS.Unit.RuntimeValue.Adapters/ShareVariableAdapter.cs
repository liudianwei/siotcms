using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Adapters;

public class ShareVariableAdapter : KnowsVariableAdapter, IVariableLookup
{
	private readonly IHttpClientFactory _httpClientFactory;

	private readonly Dictionary<string, HttpClient> _clients = new Dictionary<string, HttpClient>();

	private readonly Dictionary<string, ShareVariableConfig> _variableConfigMap = new Dictionary<string, ShareVariableConfig>();

	private readonly Dictionary<string, ShareTunnelConfig> _variableTunnelConfigMap = new Dictionary<string, ShareTunnelConfig>();

	private readonly Dictionary<TunnelInfo, IReadOnlyList<VariableInfo>> _variables;

	private readonly ILogger _logger;

	private CancellationTokenSource? _listenTokenSource;

	private readonly List<Task> _listenTask = new List<Task>();

	private static Dictionary<string, DateTime> _lastAliveTimes = new Dictionary<string, DateTime>();

	public override string Name => "share";

	public override IVariableLookup VariableLookup => this;

	public bool Support => true;

	public ShareVariableAdapter(Dictionary<TunnelInfo, IReadOnlyList<VariableInfo>> variables, IVariableDataCachePool dataCache, IHttpClientFactory httpClientFactory, ILogger logger)
		: base(variables.SelectMany((KeyValuePair<TunnelInfo, IReadOnlyList<VariableInfo>> x) => x.Value).ToList(), dataCache)
	{
		_variables = variables;
		_httpClientFactory = httpClientFactory;
		_logger = logger;
		foreach (KeyValuePair<TunnelInfo, IReadOnlyList<VariableInfo>> variable in variables)
		{
			foreach (VariableInfo item in variable.Value)
			{
				_variableConfigMap[item.Name] = item.GetConfig<ShareVariableConfig>();
				_variableTunnelConfigMap[item.Name] = variable.Key.GetConfig<ShareTunnelConfig>();
			}
		}
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		return Variables;
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> OnReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		names = names.Intersect(SupportVariables).ToList();
		IEnumerable<IGrouping<string, string>> enumerable = from x in names
			group x by _variableTunnelConfigMap[x].Server + ":" + _variableTunnelConfigMap[x].Port;
		Dictionary<string, string?> results = new Dictionary<string, string>();
		foreach (IGrouping<string, string> item in enumerable)
		{
			HttpClient client = await GetShareTunnelHttpClientAsync(item.Key);
			Dictionary<string, string> shareNameDic = names.ToDictionary((string x) => x, (string x) => _variableConfigMap[x].ShareTag);
			HttpResponseMessage httpResponseMessage = await client.PostAsJsonAsync($"/api/v1/variable/getvaluesraw?traceId={traceId ?? Guid.NewGuid()}", shareNameDic.Values.Distinct(), token);
			httpResponseMessage.EnsureSuccessStatusCode();
			Dictionary<string, object> dictionary = await httpResponseMessage.Content.ReadFromJsonAsync<Dictionary<string, object>>((JsonSerializerOptions?)null, token);
			if (dictionary == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> item2 in shareNameDic)
			{
				results[item2.Key] = dictionary.GetValueOrDefault(item2.Value)?.ToString();
			}
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>>
		{
			Code = ReadWriteCodeResult.Success,
			Content = ((IEnumerable<KeyValuePair<string, string>>)results).ToDictionary((Func<KeyValuePair<string, string>, string>)((KeyValuePair<string, string> x) => x.Key), (Func<KeyValuePair<string, string>, IVariableValue>)((KeyValuePair<string, string> x) =>
			{
				VariableInfo tag = GetTag(x.Key);
				return new VariableValue
				{
					Value = tag.ToValue(x.Value),
					DataQuality = DataQuality.Good,
					Tag = tag
				};
			}))
		};
	}

	protected override bool NeedCacheWriteAndNotify(IReadOnlyDictionary<string, object?> variables, ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? result)
	{
		return false;
	}

	protected override async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> OnWriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		List<string> names = variables.Keys.Intersect(SupportVariables).ToList();
		IEnumerable<IGrouping<string, string>> enumerable = from x in names
			group x by _variableTunnelConfigMap[x].Server + ":" + _variableTunnelConfigMap[x].Port;
		Dictionary<string, DataQuality?> results = new Dictionary<string, DataQuality?>();
		foreach (IGrouping<string, string> item in enumerable)
		{
			HttpClient client = await GetShareTunnelHttpClientAsync(item.Key);
			Dictionary<string, string> shareNameDic = names.ToDictionary((string x) => x, (string x) => _variableConfigMap[x].ShareTag);
			Dictionary<string, string> value = variables.ToDictionary((KeyValuePair<string, object> x) => shareNameDic[x.Key], (KeyValuePair<string, object> x) => x.Value?.ToString());
			HttpResponseMessage httpResponseMessage = await client.PostAsJsonAsync("/api/v1/variable/setvalues", value, token);
			httpResponseMessage.EnsureSuccessStatusCode();
			WriteVariableResult writeVariableResult = await httpResponseMessage.Content.ReadFromJsonAsync<WriteVariableResult>((JsonSerializerOptions?)null, token);
			if (writeVariableResult == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> item2 in shareNameDic)
			{
				results[item2.Key] = writeVariableResult.Items.GetValueOrDefault(item2.Value)?.Quality ?? DataQuality.NotExist;
			}
		}
		return new ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>
		{
			Code = ReadWriteCodeResult.Success,
			Content = results
		};
	}

	public override VariableInfo? GetTag(string name)
	{
		DicVariables.TryGetValue(name, out VariableInfo value);
		return value;
	}

	public override ReadWriteMode? GetReadWriteMode(string name)
	{
		return ReadWriteMode.ReadWrite;
	}

	public ShareVariableAdapter LoadValues()
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (string supportVariable in SupportVariables)
		{
			dictionary[supportVariable] = new VariableValue
			{
				DataQuality = DataQuality.DeviceDisconnect,
				Mode = GetReadWriteMode(supportVariable).GetValueOrDefault(),
				UpdateTime = DateTime.Now,
				Tag = GetTag(supportVariable),
				Value = null
			};
		}
		if (dictionary.Count > 0)
		{
			DataCachePool.Default.WriteAndNotify(dictionary, this, DateTime.Now);
		}
		return this;
	}

	public void EnableListen()
	{
		_listenTokenSource = new CancellationTokenSource();
		foreach (KeyValuePair<TunnelInfo, IReadOnlyList<VariableInfo>> variable in _variables)
		{
			Task item = ListenTask(variable.Key, variable.Value, _listenTokenSource.Token);
			_listenTask.Add(item);
		}
	}

	public void DisableListen()
	{
		_listenTokenSource?.Cancel();
		_listenTokenSource = null;
		_listenTask.Clear();
	}

	private async Task ListenTask(TunnelInfo tunnel, IReadOnlyList<VariableInfo> tags, CancellationToken token = default(CancellationToken))
	{
		ShareTunnelConfig config = tunnel.GetConfig<ShareTunnelConfig>();
		string tunnelAddress = config.Server + ":" + config.Port;
		Dictionary<string, VariableInfo> dicTagInfo = tags.ToDictionary((VariableInfo x) => x.Name, (VariableInfo x) => x);
		Dictionary<string, string> dicLocalNameToShareName = tags.ToDictionary((VariableInfo x) => x.Name, (VariableInfo x) => _variableConfigMap[x.Name].ShareTag);
		Dictionary<string, VariableInfo> dicShareNameToLocalInfo = new Dictionary<string, VariableInfo>();
		foreach (KeyValuePair<string, string> item in dicLocalNameToShareName)
		{
			dicShareNameToLocalInfo[item.Value] = dicTagInfo[item.Key];
		}
		bool? connected = null;
		while (!token.IsCancellationRequested)
		{
			string traceId = Guid.NewGuid().ToString();
			_logger.LogInformation($"Create connection to {tunnel.Name}({tunnelAddress}) use trace id: {traceId}");
			try
			{
				if ((connected ?? true) ? true : false)
				{
					Disconnect(tunnel.Name, dicTagInfo.Keys.ToArray());
					connected = false;
				}
				CancellationTokenSource pingTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
				pingTokenSource.CancelAfter(TimeSpan.FromSeconds(3.0));
				HttpClient httpClient;
				try
				{
					httpClient = await GetShareTunnelHttpClientAsync(tunnelAddress, update: true, pingTokenSource.Token);
				}
				catch (Exception exception)
				{
					_logger.LogTrace(exception, "Update sse client failed");
					pingTokenSource.Token.WaitHandle.WaitOne();
					continue;
				}
				connected = true;
				DataCachePool.Default.WriteAndNotify(GetValuesFromTunnelState(tunnel.Name, state: true), this, DateTime.Now);
				CancellationTokenSource requestTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
				HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/variable/getvaluesstream?traceId=" + traceId)
				{
					Content = JsonContent.Create(dicLocalNameToShareName.Values.Distinct())
				};
				using (HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, requestTokenSource.Token))
				{
					response.EnsureSuccessStatusCode();
					await using Stream readStream = await response.Content.ReadAsStreamAsync(requestTokenSource.Token);
					Task listenTask = ListenStream(traceId, readStream, dicShareNameToLocalInfo, requestTokenSource.Token);
					while (!token.IsCancellationRequested && !listenTask.IsCompleted)
					{
						if (_lastAliveTimes.TryGetValue(traceId, out var value) && DateTime.Now.Subtract(value).TotalSeconds >= 5.0)
						{
							requestTokenSource.Cancel();
							break;
						}
						await Task.Delay(TimeSpan.FromSeconds(1.0), token);
					}
				}
				goto IL_06cb;
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, ex.Message);
				goto IL_06cb;
			}
			continue;
			IL_06cb:
			_lastAliveTimes.Remove(traceId);
		}
	}

	private async Task ListenStream(string traceId, Stream readStream, Dictionary<string, VariableInfo> remoteTagMap, CancellationToken token)
	{
		_logger.LogInformation("Begin listening connection: " + traceId);
		using StreamReader reader = new StreamReader(readStream);
		try
		{
			_lastAliveTimes[traceId] = DateTime.Now;
			while (!token.IsCancellationRequested)
			{
				SseMessage sseMessage = await ReadSseMessageAsync(reader, token);
				_logger.LogTrace("Received {traceId} SSE Message: {sseMessage}", traceId, sseMessage);
				if (sseMessage == null || token.IsCancellationRequested)
				{
					continue;
				}
				DateTime now = DateTime.Now;
				if (sseMessage.Event == "KeepAlive")
				{
					_lastAliveTimes[traceId] = now;
				}
				else
				{
					if ((!(sseMessage.Event == "TagValues") && !(sseMessage.Event == "TagChanged")) || sseMessage.Data == null)
					{
						continue;
					}
					Dictionary<string, SseTagValue> dictionary = JsonSerializer.Deserialize<Dictionary<string, SseTagValue>>(sseMessage.Data);
					if (dictionary != null)
					{
						Dictionary<string, IVariableValue> valuesFromSseValues = GetValuesFromSseValues(dictionary, remoteTagMap, now);
						if (valuesFromSseValues.Count > 0)
						{
							DataCachePool.Default.WriteAndNotify(valuesFromSseValues, this, now);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (!token.IsCancellationRequested)
			{
				_logger.LogWarning(ex, "Connection " + traceId + " broken: " + ex.Message);
			}
		}
		_logger.LogInformation("End listening connection: " + traceId);
	}

	private void Disconnect(string tunnel, string[] tags)
	{
		Dictionary<string, IVariableValue> valuesFromTunnelState = GetValuesFromTunnelState(tunnel, state: false);
		foreach (string text in tags)
		{
			valuesFromTunnelState[text] = new VariableValue
			{
				DataQuality = DataQuality.DeviceDisconnect,
				Mode = GetReadWriteMode(text).GetValueOrDefault(),
				UpdateTime = DateTime.Now,
				Tag = GetTag(text),
				Value = null
			};
		}
		DataCachePool.Default.WriteAndNotify(valuesFromTunnelState, this, DateTime.Now);
	}

	private Dictionary<string, IVariableValue> GetValuesFromTunnelState(string tunnelName, bool state)
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		VariableInfo tunnelStateSystemTag = VariableConsts.GetTunnelStateSystemTag(tunnelName);
		VariableValue value = new VariableValue
		{
			Value = state,
			DataQuality = DataQuality.Good,
			UpdateTime = DateTime.Now,
			Tag = tunnelStateSystemTag
		};
		dictionary[tunnelStateSystemTag.Name] = value;
		return dictionary;
	}

	private Dictionary<string, IVariableValue> GetValuesFromSseValues(Dictionary<string, SseTagValue> data, Dictionary<string, VariableInfo> remoteTagInfo, DateTime now)
	{
		Dictionary<string, IVariableValue> dictionary = new Dictionary<string, IVariableValue>();
		foreach (KeyValuePair<string, SseTagValue> datum in data)
		{
			VariableInfo variableInfo = remoteTagInfo[datum.Key];
			VariableValue variableValue = new VariableValue
			{
				Value = datum.Value.Value,
				DataQuality = datum.Value.Quality,
				UpdateTime = now,
				Tag = variableInfo
			};
			try
			{
				variableValue.SetClrValue(variableInfo);
			}
			catch (Exception exception)
			{
				variableValue.Value = null;
				variableValue.DataQuality = DataQuality.NotFormat;
				_logger.LogWarning(exception, $"Receive tag<{variableInfo.Name}> changed value<{datum.Value.Value}> error");
			}
			dictionary[variableInfo.Name] = variableValue;
		}
		return dictionary;
	}

	private async Task<SseMessage?> ReadSseMessageAsync(StreamReader reader, CancellationToken token)
	{
		SseMessage sseMessage = new SseMessage();
		List<string> dataBuffer = new List<string>();
		while (!token.IsCancellationRequested && reader.BaseStream.CanRead)
		{
			string text = await reader.ReadLineAsync();
			if (text == null)
			{
				return null;
			}
			if (text.StartsWith("id:"))
			{
				sseMessage.Id = text.Substring(3).Trim();
			}
			else if (text.StartsWith("event:"))
			{
				sseMessage.Event = text.Substring(6).Trim();
			}
			else if (text.StartsWith("data:"))
			{
				dataBuffer.Add(text.Substring(5).Trim());
			}
			else if (string.IsNullOrWhiteSpace(text))
			{
				sseMessage.Data = string.Join("\n", dataBuffer);
				return sseMessage;
			}
		}
		return null;
	}

	private async Task<HttpClient> GetShareTunnelHttpClientAsync(string address, bool update = false, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!_clients.TryGetValue(address, out HttpClient client))
		{
			lock (_clients)
			{
				client = _httpClientFactory.CreateClient();
				client.BaseAddress = new Uri("http://" + address);
				client.Timeout = TimeSpan.FromSeconds(30.0);
				_clients[address] = client;
			}
			update = true;
		}
		if (update)
		{
			HttpResponseMessage httpResponseMessage = await client.PostAsJsonAsync("/api/v1/auth/requesttoken", "SuperAdmin", cancellationToken);
			httpResponseMessage.EnsureSuccessStatusCode();
			string parameter = await httpResponseMessage.Content.ReadAsStringAsync(cancellationToken);
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", parameter);
		}
		return client;
	}
}
