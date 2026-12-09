using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Debugs.DataSourceImpl;

/// <summary>
/// 数据调试数据处理单元
/// </summary>
public class DataDebugDataProcessingUnit : DataProcessingUnitBase<DataDebugDataProcessingUnitConfig>, IRunningControl
{
	private readonly PubSubClient _pubSubClient;

	private readonly IMediator _mediator;

	/// <summary>
	///
	/// </summary>
	/// <param name="config"></param>
	/// <param name="pubSubClient"></param>
	/// <param name="mediator"></param>
	/// <param name="logger"></param>
	public DataDebugDataProcessingUnit(DataDebugDataProcessingUnitConfig config, PubSubClient pubSubClient, IMediator mediator, ILogger<DataDebugDataProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<DataDebugDataProcessingUnitConfig>>)logger)
	{
		_pubSubClient = pubSubClient;
		_mediator = mediator;
	}

	/// <inheritdoc />
	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	/// <inheritdoc />
	public void Start()
	{
		string dataDebugTopic = _pubSubClient.GetDataDebugTopic(Config.Topic);
		_pubSubClient.AddSubscriptionTopic(dataDebugTopic, OnRecv);
	}

	/// <inheritdoc />
	public void Stop()
	{
		string dataDebugTopic = _pubSubClient.GetDataDebugTopic(Config.Topic);
		_pubSubClient.RemoveSubscriptionTopic(dataDebugTopic);
	}

	/// <inheritdoc />
	protected override void Process(List<DataMessage> messages)
	{
		PushData(messages);
	}

	private void OnRecv(DataPipelineEvent @event)
	{
		List<DataMessage> dataMessages = @event.DataMessages;
		PushData(dataMessages);
	}

	private void PushData(List<DataMessage> messages)
	{
		List<DataDebugCreateDto> list = new List<DataDebugCreateDto>();
		foreach (DataMessage message in messages)
		{
			foreach (ProcessFlowInfo item in message.ProcessFlowInfos.Where((ProcessFlowInfo e) => e.HasUnhandledDebugInfo))
			{
				list.Add(new DataDebugCreateDto
				{
					RecordTime = item.CompleteTime,
					TableId = Config.TableId,
					TableName = Config.TableName,
					Info = item.GetDebugInfo()?.ToString()
				});
			}
			message.UpdateProcessFlowInfo(this, new ProcessFlowPayload());
		}
		if (list.Count > 0)
		{
			_mediator.Send(new DataDebugAddListRequest(list)).GetAwaiter().GetResult();
		}
	}
}
