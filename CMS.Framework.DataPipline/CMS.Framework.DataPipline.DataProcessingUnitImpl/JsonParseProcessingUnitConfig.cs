using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class JsonParseProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "JsonParse";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(JsonParseProcessingUnit);

	public string InputDataKey { get; set; }

	public JsonParseProcessingUnitConfig(string id, string inputDataKey)
	{
		ID = id;
		InputDataKey = inputDataKey;
	}

	public void Check()
	{
	}
}
