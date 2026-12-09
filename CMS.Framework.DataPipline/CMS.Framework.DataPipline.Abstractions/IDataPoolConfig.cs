using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Framework.DataPipline.Abstractions;

public interface IDataPoolConfig : IDataPipelinePartsConfig
{
	string GroupName { get; set; }

	MetadataBasicInfo MetadataBasicInfo { get; set; }
}
