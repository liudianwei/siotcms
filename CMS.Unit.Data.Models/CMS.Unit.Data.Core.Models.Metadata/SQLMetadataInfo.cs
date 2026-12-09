using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.Models.Metadata;

public class SQLMetadataInfo<TMetadataFieldInfo> : MetadataBasicInfo, ISQLMetadataInfoWithFields where TMetadataFieldInfo : SQLMetadataFieldInfo
{
	public string ConnectionString { get; set; }

	public List<TMetadataFieldInfo> MetadataFieldInfos { get; set; }

	List<SQLMetadataFieldInfo> ISQLMetadataInfoWithFields.MetadataFieldInfos => MetadataFieldInfos.OfType<SQLMetadataFieldInfo>().ToList();
}
