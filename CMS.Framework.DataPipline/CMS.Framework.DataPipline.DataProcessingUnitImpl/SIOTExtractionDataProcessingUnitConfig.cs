using System;
using CMS.Framework.DataPipline.Abstractions;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class SIOTExtractionDataProcessingUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "SIOTExtraction";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(SIOTExtractionDataProcessingUnit);

	public string[] Variables { get; set; }

	public bool IsCheckDataQuality { get; set; }

	public SIOTExtractionDataProcessingUnitConfig(string id, string[] variables, bool isCheckDataQuality)
	{
		ID = id;
		Variables = variables ?? throw new ArgumentNullException("variables");
		IsCheckDataQuality = isCheckDataQuality;
	}

	public void Check()
	{
	}
}
