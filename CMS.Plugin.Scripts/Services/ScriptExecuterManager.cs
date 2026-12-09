using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Scripts.Hubs;
using CMS.Unit.Scripts.Abstractions;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Syc.ScriptExecuter.Service;

namespace CMS.Plugin.Scripts.Services;

public class ScriptExecuterManager : IScriptExecuterManager
{
	protected class StateChangedEventArgs : EventArgs
	{
		public ScriptExecuterInfo Info { get; }

		public ConnectivityState From { get; }

		public ConnectivityState To { get; }

		public StateChangedEventArgs(ScriptExecuterInfo info, ConnectivityState from, ConnectivityState to)
		{
			Info = info;
			From = from;
			To = to;
		}
	}

	protected class ScriptExecuterInfo
	{
		public readonly GrpcChannel Channel;

		public readonly CancellationTokenSource TokenSource;

		public readonly Task StateTask;

		public readonly ScriptingExecuter.ScriptingExecuterClient Client;

		public readonly ScriptInfo.ScriptInfoClient ScriptInfoClient;

		public readonly Task ScriptStreamTask;

		public readonly IHubContext<ScriptHub> ScriptHubContext;

		public readonly ILogger<ScriptExecuterInfo> Logger;

		public readonly Uri Uri;

		public readonly Guid Id;

		public event EventHandler<StateChangedEventArgs>? StateChanged;

		public ScriptExecuterInfo(Uri uri, GrpcChannel channel, IHubContext<ScriptHub> scriptHubContext, ILogger<ScriptExecuterInfo> logger)
		{
			Id = Guid.NewGuid();
			Uri = uri;
			Channel = channel;
			ScriptHubContext = scriptHubContext;
			TokenSource = new CancellationTokenSource();
			StateTask = Task.Factory.StartNew((Func<Task>)LookupStateAsync).Unwrap();
			Client = new ScriptingExecuter.ScriptingExecuterClient(channel);
			ScriptInfoClient = new ScriptInfo.ScriptInfoClient(channel);
			Logger = logger;
			ScriptStreamTask = Task.Factory.StartNew((Func<Task>)Send).Unwrap();
		}

		private async Task Send()
		{
			while (!TokenSource.IsCancellationRequested)
			{
				try
				{
					using AsyncServerStreamingCall<MsgReponse> call = Client.AllDataStream(new EmptyMsgRequest());
					while (await call.ResponseStream.MoveNext(TokenSource.Token))
					{
						MsgReponse current = call.ResponseStream.Current;
						lock (_cacheLock)
						{
							_cache.Add(current);
							if (_cache.Count > 1000)
							{
								_cache.RemoveRange(0, _cache.Count - 1000);
							}
						}
						List<ScriptCallbackInfo> list = ScriptConnectionDispatcher.Instance.ToList();
						foreach (ScriptCallbackInfo item in list)
						{
							await ScriptHubContext.Clients.Client(item.ConnectionId).SendAsync(item.CallbackId, new
							{
								type = current.Type,
								notFound = current.NotFound,
								time = current.Time.ToDateTime().ToLocalTime(),
								data = current.Data,
								traceId = current.TraceId,
								mode = current.Mode,
								projectId = current.ProjectId,
								scriptId = current.ScriptId,
								info = new
								{
									exception = current.Info.Exception,
									result = current.Info.Result,
									packageSources = current.Info.PackageSources.ToArray(),
									trace = current.Info.Trace,
									arguments = current.Info.Arguments.ToArray(),
									startTime = current.Info.StartTime?.ToDateTime().ToLocalTime(),
									endTime = current.Info.EndTime?.ToDateTime().ToLocalTime(),
									state = current.Info.State,
									script = current.Info.Script,
									runningTime = current.Info.RunningTime.ToTimeSpan().TotalMilliseconds
								},
								logs = current.LogBodys.Select((GLogBody x) => new
								{
									message = x.Message,
									level = x.Level,
									time = x.Time.ToDateTime().ToLocalTime()
								}).ToArray()
							});
						}
					}
				}
				catch (Exception exception)
				{
					Logger.LogWarning(exception, "{uri} fail to connect", Uri.ToString());
					await Task.Delay(5000);
				}
			}
		}

		private async Task LookupStateAsync()
		{
			ConnectivityState state = Channel.State;
			while (!TokenSource.IsCancellationRequested)
			{
				await Channel.WaitForStateChangedAsync(state, TokenSource.Token);
				ConnectivityState state2 = Channel.State;
				StateChanged?.Invoke(this, new StateChangedEventArgs(this, state, state2));
				Logger.LogInformation("{uri} from {from} change to {to}", Uri, state, state2);
				state = state2;
			}
		}
	}

	/// <summary>
	/// 储存最近的N条数据，用于需要马上获取脚本返回结果的情况.
	/// </summary>
	internal static readonly List<MsgReponse> _cache = new List<MsgReponse>();

	private static readonly object _cacheLock = new object();

	private EventHandler? _scriptExecuterReady;

	private readonly ConcurrentDictionary<Guid, ScriptExecuterInfo> channels = new ConcurrentDictionary<Guid, ScriptExecuterInfo>();

	public IServiceScopeFactory ServiceScopeFactory { get; }

	public ILogger<ScriptExecuterManager> Logger { get; }

	public int ChannelCount => channels.Count;

	public IEnumerable<Guid> Ids => channels.Keys;

	/// <summary>
	/// 脚本执行器已准备好（至少有一个可用连接）
	/// </summary>
	public event EventHandler? ScriptExecuterReady
	{
		add
		{
			if (value == null)
			{
				return;
			}
			_scriptExecuterReady = (EventHandler)Delegate.Combine(_scriptExecuterReady, value);
			if (ChannelCount > 0)
			{
				Task.Run(() =>
				{
					value(this, EventArgs.Empty);
				});
			}
		}
		remove
		{
			if (value != null)
			{
				_scriptExecuterReady = (EventHandler)Delegate.Remove(_scriptExecuterReady, value);
			}
		}
	}

	public ScriptExecuterManager(IServiceScopeFactory serviceScopeFactory, ILogger<ScriptExecuterManager> logger)
	{
		ServiceScopeFactory = serviceScopeFactory;
		Logger = logger;
	}

	public GrpcChannel? GetChannel(Guid id)
	{
		channels.TryGetValue(id, out ScriptExecuterInfo value);
		return value?.Channel;
	}

	public Uri? GetUri(Guid id)
	{
		channels.TryGetValue(id, out ScriptExecuterInfo value);
		return value?.Uri;
	}

	public bool Exists(Guid id)
	{
		return channels.ContainsKey(id);
	}

	public ScriptInfo.ScriptInfoClient? GetScriptInfoClient(out Guid? id)
	{
		return GetRandomInfo(out id);
	}

	public ScriptInfo.ScriptInfoClient? GetScriptInfoClient(Guid id)
	{
		channels.TryGetValue(id, out ScriptExecuterInfo value);
		return value?.ScriptInfoClient;
	}

	public ScriptingExecuter.ScriptingExecuterClient? GetScriptExecuterClient(Guid id)
	{
		channels.TryGetValue(id, out ScriptExecuterInfo value);
		return value?.Client;
	}

	protected virtual ScriptInfo.ScriptInfoClient? GetRandomInfo(out Guid? id)
	{
		id = null;
		if (channels.IsEmpty)
		{
			return null;
		}
		KeyValuePair<Guid, ScriptExecuterInfo> keyValuePair = channels.ElementAt(Random.Shared.Next(0, channels.Count));
		id = keyValuePair.Key;
		return keyValuePair.Value.ScriptInfoClient;
	}

	public async Task<Guid> ConnectAsync(Uri uri, GrpcChannelOptions options)
	{
		Logger.LogInformation("Try to connect {uri}", uri);
		bool wasReady = ChannelCount > 0;
		GrpcChannel channel = GrpcChannel.ForAddress(uri, options);
		await channel.ConnectAsync();
		Logger.LogInformation("Connected to {uri}", uri);
		using IServiceScope serviceScope = ServiceScopeFactory.CreateScope();
		IHubContext<ScriptHub> requiredService = serviceScope.ServiceProvider.GetRequiredService<IHubContext<ScriptHub>>();
		ILogger<ScriptExecuterInfo> requiredService2 = serviceScope.ServiceProvider.GetRequiredService<ILogger<ScriptExecuterInfo>>();
		ScriptExecuterInfo scriptExecuterInfo = new ScriptExecuterInfo(uri, channel, requiredService, requiredService2);
		scriptExecuterInfo.StateChanged += OnInfoStateChanged;
		channels.TryAdd(scriptExecuterInfo.Id, scriptExecuterInfo);
		if (!wasReady && ChannelCount > 0)
		{
			_scriptExecuterReady?.Invoke(this, EventArgs.Empty);
		}
		return scriptExecuterInfo.Id;
	}

	public bool DisConnect(Guid id)
	{
		if (channels.TryRemove(id, out ScriptExecuterInfo value))
		{
			Logger.LogInformation("Channel {uri} shutdown!", value.Uri);
			value.TokenSource.Cancel();
			value.StateChanged -= OnInfoStateChanged;
			return true;
		}
		return false;
	}

	public bool IsScriptExecuterReady()
	{
		return ChannelCount > 0;
	}

	public IEnumerable<object> GetMsgReponses(string id)
	{
		lock (_cacheLock)
		{
			return _cache.Where((MsgReponse e) => e.ScriptId == id).ToList();
		}
	}

	private void OnInfoStateChanged(object? sender, StateChangedEventArgs e)
	{
		if (e.To != ConnectivityState.Connecting && e.To != ConnectivityState.Ready)
		{
			DisConnect(e.Info.Id);
			Logger.LogInformation("Disconnected script executer with id {id}", e.Info.Id);
		}
	}
}
