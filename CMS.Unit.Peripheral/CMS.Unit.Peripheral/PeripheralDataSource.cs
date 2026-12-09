using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Unit.Peripheral;

public class PeripheralDataSource : DataSourceBase<PeripheralDataSourceConfig>, IRunningControl
{
	private readonly PeripheralManager peripheralManager;

	private readonly IVariableDataCache _dataCache;

	private CancellationTokenSource? tokenSource;

	private readonly IServiceScopeFactory scopeFactory;

	private PeripheralRaiseHandler? raiseHandler;

	private readonly ILogger<PeripheralDataSource> logger;

	private readonly BackgroundThreadHelper _messageCompensationThread;

	private readonly int? _frequencySeconds;

	private bool isActiving;

	private DateTime _lastInvokeTime = DateTime.Now;

	public PeripheralDataSource(PeripheralDataSourceConfig config, PubSubClient pubSubClient, PeripheralManager peripheralManager, ILogger<PeripheralDataSource> logger, IServiceScopeFactory scopeFactory, IVariableDataCache dataCache)
		: base(config, pubSubClient)
	{
		_messageCompensationThread = new BackgroundThreadHelper(TimeSpan.FromSeconds(1.0), MessageCompensationThreadFunc);
		_frequencySeconds = Config.FrequencyUnit.ToSeconds(Config.FrequencyValue);
		this.peripheralManager = peripheralManager;
		this.logger = logger;
		this.scopeFactory = scopeFactory;
		_dataCache = dataCache;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	private void MessageCompensationThreadFunc()
	{
		if (_frequencySeconds.HasValue && isActiving && (DateTime.Now - _lastInvokeTime).TotalSeconds > (double?)_frequencySeconds)
		{
			DataMessage dataMessage = GetDataMessage();
			if (logger.IsEnabled(LogLevel.Trace))
			{
				logger.LogTrace("【" + ID + "】Invoked By MessageCompensationThread,Peripheral," + dataMessage.ToJsonString());
			}
			PublishDataMessage(dataMessage);
		}
	}

	private async void LoopSend(object? state)
	{
		PeripheralDataSource peripheralDataSource = (PeripheralDataSource)state;
		CancellationTokenSource tk = peripheralDataSource.tokenSource;
		PeripheralRaiseHandler handler = peripheralDataSource.raiseHandler;
		while (!tk.IsCancellationRequested)
		{
			try
			{
				await handler.BuiltDataReader.ReadAsync(tk.Token);
				DataMessage dataMessage = GetDataMessage();
				if (logger.IsEnabled(LogLevel.Trace))
				{
					logger.LogTrace("【" + ID + "】Invoked By MessageCompensationThread,Peripheral," + dataMessage.ToJsonString());
				}
				PublishDataMessage(dataMessage);
			}
			catch (Exception ex)
			{
				if (!(ex is OperationCanceledException))
				{
					logger.LogError($"【{ID}】Invoked By MessageCompensationThread,Peripheral,{ex}");
				}
			}
		}
	}

	void IRunningControl.Start()
	{
		raiseHandler = new PeripheralRaiseHandler(new BeginPeripheralDataEventRequest
		{
			UseCustom = true,
			ForceRequests = Config.Peripherals
		}, logger);
		peripheralManager.DataRaised += OnPeripheralManagerDataRaised;
		if (_frequencySeconds.HasValue)
		{
			_messageCompensationThread.Start();
		}
		tokenSource?.Cancel();
		tokenSource = new CancellationTokenSource();
		Task.Factory.StartNew(LoopSend, this, TaskCreationOptions.LongRunning);
	}

	private async void OnPeripheralManagerDataRaised(PeripheralRunner runner, PeripheralDataRaisedEventArgs args)
	{
		try
		{
			PeripheralRaiseHandler handler = raiseHandler;
			if (handler != null)
			{
				await handler.HandleAsync(new PeripheralDataRaisedData(runner, args));
				Volatile.Write(ref isActiving, handler.IsAnyRaising);
			}
		}
		catch (Exception ex)
		{
			logger.LogError(ex.ToString());
		}
	}

	private DataMessage GetDataMessage(Action<ProcessFlowPayload>? payloadSetting = null)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.ID = Guid.NewGuid().ToString("N");
		dataMessage.DataSourceConfig = new DataSourceConfig
		{
			ID = Config.ID,
			Type = Config.Type
		};
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> data = ((Config.MetadataInfo != null) ? Config.MetadataInfo.MetadataFieldInfos.ToDictionary((SIOTMetadataFieldInfo p) => p.Name, (SIOTMetadataFieldInfo p) => GetTagValue(p.VariableName)) : Config.MetadataFieldInfos.ToDictionary((SIOTMetadataFieldInfo x) => x.Name, (SIOTMetadataFieldInfo x) => GetTagValue(x.VariableName)));
		ProcessFlowPayload processFlowPayload = new ProcessFlowPayload
		{
			Data = data
		};
		payloadSetting?.Invoke(processFlowPayload);
		dataMessage.UpdateProcessFlowInfo(this, processFlowPayload);
		_lastInvokeTime = DateTime.Now;
		return dataMessage;
	}

	private object? GetTagValue(string tag)
	{
		return _dataCache.GetEntity(tag)?.Value;
	}

	void IRunningControl.Stop()
	{
		peripheralManager.DataRaised -= OnPeripheralManagerDataRaised;
		if (_frequencySeconds.HasValue)
		{
			_messageCompensationThread.Stop();
		}
		raiseHandler = null;
		tokenSource?.Cancel();
	}
}
