using System.Collections.Generic;

namespace CMS.Framework.DataPipline.Models.Metadata;

public class SIOTMetadataInfo : MetadataBasicInfo
{
	public List<SIOTMetadataFieldInfo> MetadataFieldInfos { get; set; }
}
