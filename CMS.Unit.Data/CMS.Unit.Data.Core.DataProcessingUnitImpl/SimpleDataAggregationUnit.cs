using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class SimpleDataAggregationUnit : DataProcessingUnitBase<SimpleDataAggregationUnitConfig>
{
	protected override void Process(List<DataMessage> messages)
	{
		DataMessage sourceMsg = messages.First();
		List<Dictionary<string, object>> list = Query();
		messages.Clear();
		list.ForEach((Dictionary<string, object> resultItem) =>
		{
			DataMessage dataMessage = sourceMsg.ToJsonString().FromJsonString<DataMessage>();
			dataMessage.AddProcessFlowInfo(this);
			dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = resultItem
			});
			messages.Add(dataMessage);
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SimpleDataAggregationUnit(SimpleDataAggregationUnitConfig config, ILogger<SimpleDataAggregationUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<SimpleDataAggregationUnitConfig>>)logger)
	{
	}

	private List<Dictionary<string, object>> Query()
	{
		throw new NotImplementedException();
	}
}
