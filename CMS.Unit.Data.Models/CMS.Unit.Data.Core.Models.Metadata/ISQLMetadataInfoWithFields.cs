using System.Collections.Generic;

namespace CMS.Unit.Data.Core.Models.Metadata;

public interface ISQLMetadataInfoWithFields
{
	List<SQLMetadataFieldInfo> MetadataFieldInfos { get; }
}
