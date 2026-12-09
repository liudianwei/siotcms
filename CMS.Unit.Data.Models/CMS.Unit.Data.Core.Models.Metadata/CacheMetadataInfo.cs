using System.Collections.Generic;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.Models.Metadata;

public class CacheMetadataInfo : MetadataBasicInfo
{
	public List<CacheMetadataFieldInfo> MetadataFieldInfos { get; set; }
}
