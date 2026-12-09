using CMS.Framework.DataPipline.Models.Metadata;

namespace CMS.Unit.Data.Core.Models.Metadata;

public class SQLMetadataFieldInfo : MetadataFieldBasicInfo
{
	public string? TableName { get; set; }

	public string? ColumnName { get; set; }

	public string? SupplementTime { get; set; }
}
