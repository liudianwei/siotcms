using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class SIOTExtractionDataProcessingUnit : DataProcessingUnitBase<SIOTExtractionDataProcessingUnitConfig>
{
	private readonly IVariableDataCache _dataCache;

	private new readonly ILogger _logger;

	protected override void Process(List<DataMessage> messages)
	{
		DateTime now = DateTime.Now;
		_logger.LogInformation("SIOTExtractionDataProcessingUnit.Process于 {ProcessTime}", now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		Dictionary<string, object?> tagValues = GetTagValues(out var lastUpdateTime);
		if (lastUpdateTime > now)
		{
			lastUpdateTime = now;
		}
		_logger.LogInformation("变量最后更新时间为 {LastUpdateTime}", lastUpdateTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
		bool isBreak = tagValues.Count != Config.Variables.Count();
		tagValues.Add("SITOExtractionTimeKey", lastUpdateTime);
		messages.ForEach((DataMessage message) =>
		{
			ProcessFlowPayload payload = new ProcessFlowPayload
			{
				Data = tagValues
			};
			message.UpdateProcessFlowInfo(this, payload, isBreak);
		});
	}

	private Dictionary<string, object?> GetTagValues(out DateTime lastUpdateTime)
	{
		DateTime? dateTime = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string[] variables = Config.Variables;
		foreach (string text in variables)
		{
			IVariableValue entity = _dataCache.GetEntity(text);
			if (Config.IsCheckDataQuality)
			{
				if (entity == null)
				{
					_logger.LogInformation("变量 " + text + " 从IVariableDataCache中读取数值失败。");
					break;
				}
				if (entity.DataQuality != DataQuality.Good)
				{
					_logger.LogInformation($"变量 {text} 的DataQuality为{entity.DataQuality}，请检查设备连接情况！");
					break;
				}
			}
			if (!dateTime.HasValue || (entity != null && entity.UpdateTime > dateTime))
			{
				dateTime = entity?.UpdateTime;
			}
			dictionary[text] = entity?.Value;
		}
		lastUpdateTime = dateTime ?? DateTime.Now;
		return dictionary;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SIOTExtractionDataProcessingUnit(SIOTExtractionDataProcessingUnitConfig config, IVariableDataCache dataCache, ILogger<SIOTExtractionDataProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<SIOTExtractionDataProcessingUnitConfig>>)logger)
	{
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}
}
