using CMS.Framework.DataPipline.Const;

namespace CMS.Framework.DataPipline.Models.Metadata;

public class MetadataFieldBasicInfo
{
	public string Name { get; set; }

	public FieldDataType Type { get; set; }

	public bool PrimaryKey { get; set; }

	public bool NotNull { get; set; }

	public string? DefaultValue { get; set; }

	public string? Description { get; set; }
}
