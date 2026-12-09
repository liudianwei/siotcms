using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.Models;

public class DataMessage
{
	private readonly Dictionary<string, ProcessFlowInfo> _processFlowInfos = new Dictionary<string, ProcessFlowInfo>();

	public string ID { get; set; } = Guid.NewGuid().ToString("N");

	public DataSourceConfig DataSourceConfig { get; set; }

	public List<ProcessFlowInfo> ProcessFlowInfos
	{
		get
		{
			if (_processFlowInfos.Count != 0)
			{
				return _processFlowInfos.Values.ToList();
			}
			return null;
		}
		set
		{
			value.ForEach((ProcessFlowInfo p) =>
			{
				_processFlowInfos.Add(p.NodeID, p);
			});
		}
	}

	public DateTime CreateTime { get; } = DateTime.Now;

	public DataMessage(IDataPipelinePartsConfig dataSourceConfig)
	{
		ID = Guid.NewGuid().ToString("N");
		DataSourceConfig = new DataSourceConfig
		{
			ID = dataSourceConfig.ID,
			Type = dataSourceConfig.Type
		};
	}

	public DataMessage(string dataSourceConfigID, string dataSourceConfigType)
	{
		ID = Guid.NewGuid().ToString("N");
		DataSourceConfig = new DataSourceConfig
		{
			ID = dataSourceConfigID,
			Type = dataSourceConfigType
		};
	}

	public DataMessage()
	{
	}

	public void AddProcessFlowInfo(IDataPipelineParts processingUnit)
	{
		if (!_processFlowInfos.ContainsKey(processingUnit.ID))
		{
			_processFlowInfos[processingUnit.ID] = new ProcessFlowInfo
			{
				NodeType = processingUnit.NodeType.ToString(),
				NodeID = processingUnit.ID,
				FNodeID = FindLastProcessFlowInfo()?.NodeID,
				StepIndex = _processFlowInfos.Count,
				AcceptTime = DateTime.Now
			};
		}
	}

	public void UpdateProcessFlowInfo(IDataPipelineParts processingUnit, ProcessFlowPayload payload, bool isBreak = false)
	{
		if (_processFlowInfos.ContainsKey(processingUnit.ID))
		{
			_processFlowInfos[processingUnit.ID].CompleteTime = DateTime.Now;
			_processFlowInfos[processingUnit.ID].Payload = payload;
			_processFlowInfos[processingUnit.ID].IsBreak = isBreak;
		}
	}

	public void UpdateProcessFlowInfo(IDataPipelineParts processingUnit, Exception errorInfo)
	{
		if (_processFlowInfos.ContainsKey(processingUnit.ID))
		{
			_processFlowInfos[processingUnit.ID] = new ProcessFlowInfo
			{
				CompleteTime = DateTime.Now,
				IsError = true,
				ErrorInfo = errorInfo
			};
		}
	}

	public void UpdateProcessFlowInfo(IDataPipelineParts processingUnit, object debugInfo)
	{
		if (_processFlowInfos.ContainsKey(processingUnit.ID))
		{
			_processFlowInfos[processingUnit.ID].CompleteTime = DateTime.Now;
			_processFlowInfos[processingUnit.ID].SetDebugInfo(debugInfo);
		}
	}

	public Dictionary<string, object> GetFlowDynamicParamMap()
	{
		Dictionary<string, object> allProperty = new Dictionary<string, object>();
		_processFlowInfos.Values.ToList().ForEach((ProcessFlowInfo item) =>
		{
			ProcessFlowPayload payload = item.Payload;
			if (payload != null)
			{
				payload.Data.ToList().ForEach((KeyValuePair<string, object> rawKV) =>
				{
					allProperty[rawKV.Key] = rawKV.Value;
				});
			}
		});
		return allProperty;
	}

	public DataMessage Copy(IDataPipelineParts dataPipelineParts, object? debugInfo = null)
	{
		DataMessage dataMessage = this.ToJsonString().FromJsonString<DataMessage>();
		dataMessage.AddProcessFlowInfo(dataPipelineParts);
		if (debugInfo != null)
		{
			dataMessage.UpdateProcessFlowInfo(dataPipelineParts, debugInfo);
		}
		return dataMessage;
	}

	private ProcessFlowInfo FindLastProcessFlowInfo()
	{
		return _processFlowInfos.Values.OrderBy((ProcessFlowInfo p) => p.StepIndex).LastOrDefault();
	}
}
