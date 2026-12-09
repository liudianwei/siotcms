using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class SIOTWriteDataProcessingUnit : DataProcessingUnitBase<SIOTWriteDataProcessingUnitConfig>
{
	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private new readonly ILogger<SIOTWriteDataProcessingUnit> _logger;

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			Dictionary<string, object> writeRequest = GetWriteRequest(p);
			Write(writeRequest);
			p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = new Dictionary<string, object> { { "WrittenResultMapDataKey", writeRequest } }
			});
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SIOTWriteDataProcessingUnit(SIOTWriteDataProcessingUnitConfig config, IVariableTypeDeterminer variableTypeDeterminer, ILogger<SIOTWriteDataProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<SIOTWriteDataProcessingUnitConfig>>)logger)
	{
		_variableTypeDeterminer = variableTypeDeterminer ?? throw new ArgumentNullException("variableTypeDeterminer");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	private Dictionary<string, object> GetWriteRequest(DataMessage p)
	{
		Dictionary<string, object> flowParamMap = p.GetFlowDynamicParamMap();
		Dictionary<string, object> writeRequest = new Dictionary<string, object>();
		Config.VariableNameDataKeyMap.ToList().ForEach((KeyValuePair<string, string> kv) =>
		{
			if (flowParamMap.TryGetValue(kv.Value, out object value))
			{
				writeRequest[kv.Key] = value;
			}
		});
		return writeRequest;
	}

	private Dictionary<string, object> Write(Dictionary<string, object> writeRequest)
	{
		_variableTypeDeterminer.WriteVariableAsync(writeRequest).ContinueWith((Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> t) =>
		{
			if (t.IsCompletedSuccessfully)
			{
				IEnumerable<KeyValuePair<string, DataQuality?>> enumerable = t.Result.Content.Where((KeyValuePair<string, DataQuality?> p) => p.Value != DataQuality.Good);
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, DataQuality?> item in enumerable)
				{
					KeyValuePair<string, object> keyValuePair = writeRequest.First((KeyValuePair<string, object> p) => p.Key == item.Key);
					list.Add($"[Key:{keyValuePair.Key} Value:{keyValuePair.Value} Reason:{item.Value}]");
					writeRequest.Remove(keyValuePair.Key);
				}
				if (list.Any())
				{
					string message = "批量写变量存在失败项：" + string.Join('\n', list);
					_logger.LogError(message);
				}
			}
		}).Wait();
		return writeRequest;
	}
}
