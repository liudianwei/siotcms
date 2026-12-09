using System;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class CacheUnitConfig : IDataProcessingUnitConfig, IDataPipelinePartsConfig
{
	public string ID { get; set; }

	public string Type => "Cache";

	public string GroupName { get; set; }

	public Type HandlerType => typeof(CacheUnit);

	public CacheMetadataInfo MetadataInfo { get; set; }

	public string CleanUpVariableName { get; set; }

	public int MaxCount { get; set; }

	public int? ExpirationTime { get; set; }

	public CacheUnitConfig(string id, CacheMetadataInfo metadataInfo, string cleanUpVariableName, int maxCount, int? expirationTime)
	{
		ID = id;
		MetadataInfo = metadataInfo;
		CleanUpVariableName = cleanUpVariableName;
		MaxCount = maxCount;
		ExpirationTime = expirationTime;
	}

	public void Check()
	{
	}
}
