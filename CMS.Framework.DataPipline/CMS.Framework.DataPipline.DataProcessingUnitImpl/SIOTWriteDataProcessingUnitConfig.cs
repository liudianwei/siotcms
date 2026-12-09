using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class SIOTWriteDataProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SIOTWrite";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(SIOTWriteDataProcessingUnit);

	public Dictionary<string, string> VariableNameDataKeyMap { get; set; }

	public SIOTWriteDataProcessingUnitConfig(string id, Dictionary<string, string> variableNameDataKeyMap)
	{
		ID = id;
		VariableNameDataKeyMap = variableNameDataKeyMap ?? new Dictionary<string, string>();
	}

	public void Check()
	{
	}
}
