using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Expression;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Adapters;
using CMS.Unit.RuntimeValue.Internals;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.RuntimeValue.Models.Entities;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SYC.SIOT.Client;

namespace SYC.Unit.RuntimeValue;

public class VariableTypeDeterminer : VariableAdapterGroup, IVariableTypeDeterminer, IVariableLoader, IVariableAdapter, IDisposable, IVariableLookup, IEnumerable<IVariableAdapter>, IEnumerable
{
	private readonly ClientInfoService clientInfoService;

	private readonly IExpressionInterpreter interpreter;

	private readonly ISiotClient siotClient;

	private readonly IConfiguration configuration;

	private readonly IServiceScopeFactory serviceScopeFactory;

	private VariableTypeDeterminerLoadParams? loadParams;

	public IServiceScope? ServiceScope { get; private set; }

	public ILogger<VariableTypeDeterminer> Logger { get; }

	public VariableTypeDeterminerLoadParams? LoadParams => loadParams;

	public IVariableDataCache Cache { get; }

	public IVariableDataCachePool CachePool { get; }

	public IVariableDataSnapshotCache SnapshotCache { get; }

	public ISiotRemote SiotRemote { get; }

	public IReadOnlyDictionary<string, VariableInfo> AllTags => this.GetTagMap();

	public event EventHandler<IVariableTypeDeterminer> OnLoaded;

	public event EventHandler<IVariableTypeDeterminer> OnUnloaded;

	public VariableTypeDeterminer(IVariableDataCache cache, IVariableDataCachePool cachePool, ISiotRemote siotRemote, ILogger<VariableTypeDeterminer> logger, IServiceScopeFactory serviceScopeFactory, ClientInfoService clientInfoService, IExpressionInterpreter interpreter, IVariableDataSnapshotCache timedCache, ISiotClient siotClient, IConfiguration configuration)
		: base("root")
	{
		this.serviceScopeFactory = serviceScopeFactory;
		Logger = logger;
		Cache = cache;
		CachePool = cachePool;
		SiotRemote = siotRemote;
		SnapshotCache = timedCache;
		this.clientInfoService = clientInfoService;
		this.interpreter = interpreter;
		this.siotClient = siotClient;
		this.configuration = configuration;
		cache.CreateChannel("VariableTypeDeterminer.CacheTagChanged", OnCacheTagChangedAsync);
	}

	public Task LoadAsync(VariableTypeDeterminerLoadParams loadParams)
	{
		this.loadParams = loadParams;
		using (List<IVariableAdapter>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Dispose();
			}
		}
		Clear();
		Cache.Clear();
		ServiceScope?.Dispose();
		ServiceScope = serviceScopeFactory.CreateScope();
		ILogger<VariableTypeDeterminer> requiredService = ServiceScope.ServiceProvider.GetRequiredService<ILogger<VariableTypeDeterminer>>();
		IHttpClientFactory requiredService2 = ServiceScope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
		ExpressionVariableAdapter expressionVariableAdapter = new ExpressionVariableAdapter((from x in loadParams.GetVariableInfos(VariableType.Expression).Select((VariableInfo x) =>
			{
				string expression = interpreter.PrepareExpression(x.GetConfig<ExpressionVariableConfig>()?.Expression ?? string.Empty);
				List<VarTag> list = new List<VarTag>();
				string[] array = interpreter.DetectParameter(expression);
				string[] array2 = array;
				foreach (string parameter in array2)
				{
					VarTag varTag = loadParams.Tags.FirstOrDefault((VarTag varTag2) => varTag2.Name == parameter);
					if (varTag == null)
					{
						return (ExpressionMapping)null;
					}
					list.Add(varTag);
				}
				ExpressionParameter[] parameters = list.Select((VarTag tag) => GetExpressionVerifyParameter(tag)).ToArray();
				IExpression expression2 = GetExpression(x, interpreter, expression, parameters);
				return (expression2 == null) ? null : new ExpressionMapping(x, expression2, array);
			})
			where x != null
			select (x)).ToArray(), this, CachePool);
		Add(expressionVariableAdapter);
		VariableInfo[] variableInfos = loadParams.GetVariableInfos(VariableType.Mapping);
		Add(new IoMappingVariableAdapter(variableInfos.Where((VariableInfo x) =>
		{
			if (!x.Config.HasValue)
			{
				return false;
			}
			MappingVariableConfig mappingConfig = x.GetConfig<MappingVariableConfig>();
			if (string.IsNullOrWhiteSpace(mappingConfig.MappingVariable))
			{
				return false;
			}
			VarTag varTag = loadParams.Tags.FirstOrDefault((VarTag varTag2) => varTag2.Name == mappingConfig.MappingVariable);
			return (varTag != null && varTag.DataType == x.DataType) ? true : false;
		}).Select((VariableInfo x) =>
		{
			MappingVariableConfig mappingConfig = x.GetConfig<MappingVariableConfig>();
			return new IoMapping(loadParams.Tags.FirstOrDefault((VarTag varTag) => varTag.Name == mappingConfig.MappingVariable).ToInfo(), x, mappingConfig.ReadWriteMode);
		}).ToArray(), this, CachePool));
		Add(new SystemVariableAdapter(loadParams.GetVariableInfos(VariableType.System), CachePool, serviceScopeFactory, requiredService));
		SiotVariableAdapter siotVariableAdapter = new SiotVariableAdapter(loadParams.GetVariableInfos(VariableType.IO), CachePool, SiotRemote, siotClient, configuration);
		Add(siotVariableAdapter);
		InnerVariableAdapter innerVariableAdapter = new InnerVariableAdapter(loadParams.GetVariableInfos(VariableType.Inner), CachePool, serviceScopeFactory, requiredService);
		Add(innerVariableAdapter);
		ShareVariableAdapter shareVariableAdapter = new ShareVariableAdapter(loadParams.GetVariableTunnelInfos(VariableType.Share), CachePool, requiredService2, requiredService);
		Add(shareVariableAdapter);
		expressionVariableAdapter.LoadValues();
		siotVariableAdapter.LoadValues();
		innerVariableAdapter.LoadValues(loadParams.Data).LoadClientValues((from x in clientInfoService.GetAllClientInfo()
			select x.Id).ToArray(), loadParams.Data);
		shareVariableAdapter.LoadValues();
		shareVariableAdapter.EnableListen();
		clientInfoService.ClientAdded += OnClientAdded;
		OnLoaded?.Invoke(this, this);
		return Task.CompletedTask;
	}

	private void OnClientAdded(object? sender, ClientChangedEventArgs e)
	{
		(this.GetAdapterByName("inner") as InnerVariableAdapter)?.LoadClientValues(e.Info.Id, loadParams?.Data ?? Array.Empty<VarData>());
	}

	private IExpression? GetExpression(VariableInfo tag, IExpressionInterpreter interpreter, string expression, params ExpressionParameter[] parameters)
	{
		try
		{
			if (VariableDataType.IntegerTypes.HasFlag(tag.DataType))
			{
				expression = $"{"this"}.{"TRUNC"}({expression})";
			}
			if (VariableDataType.Bool.HasFlag(tag.DataType))
			{
				return interpreter.Build(expression, typeof(bool?), parameters);
			}
			if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(tag.DataType))
			{
				return interpreter.Build(expression, typeof(decimal?), parameters);
			}
			if (VariableDataType.DateTimeTypes.HasFlag(tag.DataType))
			{
				return interpreter.Build(expression, typeof(DateTime?), parameters);
			}
			if (VariableDataType.StringTypes.HasFlag(tag.DataType))
			{
				return interpreter.Build(expression, typeof(string), parameters);
			}
		}
		catch
		{
			return null;
		}
		return null;
	}

	private ExpressionParameter GetExpressionVerifyParameter(VarTag tag)
	{
		if (VariableDataType.Bool.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(bool?));
		}
		if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(decimal?));
		}
		if (VariableDataType.DateTimeTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(DateTime?));
		}
		if (VariableDataType.StringTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(string));
		}
		throw new NotSupportedException(tag.DataType.ToString());
	}

	public object? ToValue(string name, string? input)
	{
		VariableInfo variableInfo = this.FindTag(name);
		if (variableInfo != null)
		{
			variableInfo.ToValue(input);
		}
		return input;
	}

	public override async Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> ReadVariableAsync(IReadOnlyList<string> names, Guid? traceId = null, CancellationToken token = default(CancellationToken))
	{
		Logger.LogInformation("Read Variable: {names}", names);
		traceId.GetValueOrDefault();
		if (!traceId.HasValue)
		{
			Guid value = Guid.NewGuid();
			traceId = value;
		}
		using Activity activity = RuntimeValueActivitySource.ReadTagSource.StartActivity("CMS.RuntimeValue.ReadTag", ActivityKind.Internal, default(ActivityContext), (IEnumerable<KeyValuePair<string, object?>>?)new KeyValuePair<string, object>[1]
		{
			new KeyValuePair<string, object>("siotTraceId", traceId.ToString())
		}, (IEnumerable<ActivityLink>?)null, default(DateTimeOffset));
		long startTime = Stopwatch.GetTimestamp();
		RuntimeValueEventSource.Instance.IncrementIncRead(1L);
		RuntimeValueEventSource.Instance.IncrementTotalRead(1L);
		activity?.SetTag("variable", string.Join(",", names));
		activity?.SetTag("origin.traceid", traceId);
		ReadWriteResult<IReadOnlyDictionary<string, IVariableValue>> readWriteResult = await base.ReadVariableAsync(names, traceId, token);
		DelayMeter.readDelay.Add(new TimeSpan(Stopwatch.GetTimestamp() - startTime).TotalMilliseconds);
		readWriteResult.TraceId = activity?.TraceId.ToString();
		return readWriteResult;
	}

	public override async Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteVariableAsync(IReadOnlyDictionary<string, object?> variables, Guid? traceId = null, IEnumerable<string>? notifyVariables = null, bool force = false, CancellationToken token = default(CancellationToken))
	{
		Logger.LogInformation("Write Variable: {variables}", variables);
		traceId.GetValueOrDefault();
		if (!traceId.HasValue)
		{
			Guid value = Guid.NewGuid();
			traceId = value;
		}
		using Activity activity = RuntimeValueActivitySource.WriteTagSource.StartActivity("CMS.RuntimeValue.WriteTag", ActivityKind.Internal, default(ActivityContext), (IEnumerable<KeyValuePair<string, object?>>?)new KeyValuePair<string, object>[1]
		{
			new KeyValuePair<string, object>("siotTraceId", traceId.ToString())
		}, (IEnumerable<ActivityLink>?)null, default(DateTimeOffset));
		long startTime = Stopwatch.GetTimestamp();
		RuntimeValueEventSource.Instance.IncrementIncWrite(1L);
		RuntimeValueEventSource.Instance.IncrementTotalWrite(1L);
		activity?.SetTag("origin.traceid", traceId);
		foreach (KeyValuePair<string, object> variable in variables)
		{
			activity?.SetTag("variable." + variable.Key, variable.Value);
		}
		ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await base.WriteVariableAsync(variables, traceId, notifyVariables, force, token);
		DelayMeter.writeDelay.Add(new TimeSpan(Stopwatch.GetTimestamp() - startTime).TotalMilliseconds);
		if (readWriteResult != null)
		{
			readWriteResult.TraceId = activity?.TraceId.ToString();
		}
		return readWriteResult;
	}

	public Task UnloadAsync()
	{
		((ShareVariableAdapter)this.GetAdapterByName("share"))?.DisableListen();
		foreach (IVariableAdapter item in this.OrderBy((IVariableAdapter x) => (!(x is IoMappingVariableAdapter)) ? ((x is ExpressionVariableAdapter) ? 1 : 0) : 2))
		{
			Cache.WriteAndNotify(item.SupportVariables.ToDictionary((string x) => x, (string x) => (IVariableValue)null), item, DateTime.Now);
		}
		loadParams = null;
		clientInfoService.ClientAdded -= OnClientAdded;
		Cache.Clear();
		SnapshotCache.Clear();
		using (List<IVariableAdapter>.Enumerator enumerator2 = GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Dispose();
			}
		}
		Clear();
		ServiceScope?.Dispose();
		ServiceScope = null;
		OnUnloaded?.Invoke(this, this);
		return Task.CompletedTask;
	}

	private async Task OnCacheTagChangedAsync(TagChangedEventArgs e, CancellationToken cancellationToken)
	{
		try
		{
			int count = e.Changeds.Count;
			for (int i = 0; i < count; i++)
			{
				TagValueChanged tagValueChanged = e.Changeds[i];
				if (tagValueChanged.New != null)
				{
					SnapshotCache.AddValue(tagValueChanged.Name, tagValueChanged.New);
				}
			}
			cancellationToken.ThrowIfCancellationRequested();
			await ReceivedTagChangedAsync(Cache, e).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			try
			{
				Logger.LogError(ex2, JsonConvert.SerializeObject(e));
			}
			catch (Exception exception)
			{
				Logger.LogError(ex2, ex2.Message);
				Logger.LogError(exception, "fail to convert to json");
			}
		}
	}
}
