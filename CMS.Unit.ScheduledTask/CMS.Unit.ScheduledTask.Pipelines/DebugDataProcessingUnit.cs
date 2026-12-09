using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.ScheduledTask.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Unit.ScheduledTask.Pipelines;

public class DebugDataProcessingUnit : DataProcessingUnitBase<DebugDataProcessingUnitConfig>
{
	private readonly PubSubClient _pubSubClient;

	private readonly IMediator _mediator;

	private readonly IFilingTableRepository _filingTableRepository;

	public DebugDataProcessingUnit(DebugDataProcessingUnitConfig config, PubSubClient pubSubClient, IMediator mediator, ILogger<DebugDataProcessingUnit> logger, IFilingTableRepository filingTableRepository)
		: base(config, (ILogger<DataProcessingUnitBase<DebugDataProcessingUnitConfig>>)logger)
	{
		_pubSubClient = pubSubClient;
		_mediator = mediator;
		_filingTableRepository = filingTableRepository;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	protected override void Process(List<DataMessage> messages)
	{
		PushData(messages);
	}

	private void PushData(List<DataMessage> messages)
	{
		List<DataDebugCreateDto> dataDebugAddDTOs = new List<DataDebugCreateDto>();
		List<EventDebugCreateDto> eventDebugAddDTOs = new List<EventDebugCreateDto>();
		foreach (DataMessage message in messages)
		{
			foreach (ProcessFlowInfo item in message.ProcessFlowInfos.Where((ProcessFlowInfo e) => e.Payload?.Data != null))
			{
				if (item.Payload.Data.TryGetValue("Tracks", out object value) && value is List<ActionExecutorTrack> tracks)
				{
					ProcessAsync(tracks, dataDebugAddDTOs, eventDebugAddDTOs).GetAwaiter().GetResult();
				}
			}
			message.UpdateProcessFlowInfo(this, new ProcessFlowPayload());
		}
		SendAsync(dataDebugAddDTOs, eventDebugAddDTOs).GetAwaiter().GetResult();
	}

	public async Task SendAsync(List<DataDebugCreateDto> dataDebugAddDTOs, List<EventDebugCreateDto> eventDebugAddDTOs)
	{
		if (dataDebugAddDTOs.Count > 0)
		{
			await _mediator.Send(new DataDebugAddListRequest(dataDebugAddDTOs));
		}
		if (eventDebugAddDTOs.Count > 0)
		{
			await _mediator.Send(new EventDebugAddListRequest(eventDebugAddDTOs));
		}
	}

	public async Task ProcessAsync(List<ActionExecutorTrack> tracks, List<DataDebugCreateDto> dataDebugAddDTOs, List<EventDebugCreateDto> eventDebugAddDTOs)
	{
		if (tracks == null || tracks.Count == 0)
		{
			return;
		}
		foreach (ActionExecutorTrack item in tracks)
		{
			if (item.WriteToDataDebug && item.Exception != null && item.Context.TryGetValue("TableId", out object value) && Guid.TryParse(value?.ToString(), out var tableId))
			{
				FilingTable filingTable = (await _filingTableRepository.GetFilingTablesAsync(new List<Guid> { tableId })).FirstOrDefault();
				if (filingTable != null)
				{
					dataDebugAddDTOs.Add(new DataDebugCreateDto
					{
						RecordTime = DateTime.Now,
						TableId = tableId,
						TableName = filingTable.Name,
						Info = string.Join('|', item.Exception)
					});
				}
			}
		}
		EventDebugCreateDto item2 = new EventDebugCreateDto
		{
			TaskId = Config.TaskId,
			Title = Config.Name,
			RecordTime = tracks[0].StartTime,
			Successed = tracks.All((ActionExecutorTrack e) => e.Successed),
			Type = Config.DataType,
			Items = tracks.ConvertAll((ActionExecutorTrack e) => Build(e))
		};
		eventDebugAddDTOs.Add(item2);
	}

	private EventDebugItemDto Build(ActionExecutorTrack track)
	{
		JsonSerializerSettings settings = new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		};
		return new EventDebugItemDto
		{
			Title = track.Title,
			StartTime = track.StartTime,
			EndTime = track.EndTime,
			Input = ((track.Input == null) ? null : JsonConvert.SerializeObject(track.Input, settings)),
			Output = ((track.Output == null) ? null : JsonConvert.SerializeObject(track.Output, settings)),
			Exception = track.Exception,
			Successed = track.Successed
		};
	}
}
