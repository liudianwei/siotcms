using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Alarm.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class TableCompleteDataSource : DataSourceBase<TableCompleteDataSourceConfig>, IRunningControl
{
	private readonly IAlarmConfigService _alarmConfigService;

	private readonly ILogger _logger;

	private bool _isRunning;

	private object _runningLocker = new object();

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public TableCompleteDataSource(TableCompleteDataSourceConfig config, PubSubClient pubSubClient, IAlarmConfigService alarmConfigService, ILogger<TableCompleteDataSource> logger)
		: base(config, pubSubClient)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_alarmConfigService = alarmConfigService ?? throw new ArgumentNullException("alarmConfigService");
	}

	public new void Start()
	{
		string tableCompleteTopic = _pubSubClient.GetTableCompleteTopic(Config.MetadataInfoID);
		_pubSubClient.AddSubscriptionTopic(tableCompleteTopic, OnRecv);
	}

	public new void Stop()
	{
		string tableCompleteTopic = _pubSubClient.GetTableCompleteTopic(Config.MetadataInfoID);
		_pubSubClient.RemoveSubscriptionTopic(tableCompleteTopic);
	}

	private void OnRecv(DataPipelineEvent @event)
	{
		if (_isRunning)
		{
			return;
		}
		lock (_runningLocker)
		{
			if (_isRunning)
			{
				return;
			}
			_isRunning = true;
		}
		List<DataMessage> dataMessages = @event.DataMessages;
		Emit(dataMessages);
		_isRunning = false;
	}

	private void Emit(List<DataMessage> messages)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		ProcessFlowInfo processFlowInfo = messages.FirstOrDefault()?.ProcessFlowInfos.FirstOrDefault();
		ProcessFlowPayload payload = ((processFlowInfo == null) ? new ProcessFlowPayload() : processFlowInfo.Payload);
		dataMessage.UpdateProcessFlowInfo(this, payload);
		if (messages.FirstOrDefault().GetFlowDynamicParamMap().Keys.Contains("IsAlarmTableCompleteDataKey"))
		{
			Thread.Sleep(TimeSpan.FromSeconds(_alarmConfigService.GetConfigAsync().GetAwaiter().GetResult()
				.Frequency));
			}
			if (_logger.IsEnabled(LogLevel.Trace))
			{
				_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
			}
			PublishDataMessage(dataMessage);
		}
	}
