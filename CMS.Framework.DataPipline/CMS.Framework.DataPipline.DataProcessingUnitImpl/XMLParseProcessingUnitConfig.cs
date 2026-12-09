using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class XMLParseProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "XMLParse";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(XMLParseProcessingUnit);

	public string InputDataKey { get; set; }

	public XMLParseProcessingUnitConfig(string id, string inputDataKey)
	{
		ID = id;
		InputDataKey = inputDataKey;
	}

	public void Check()
	{
	}
}
