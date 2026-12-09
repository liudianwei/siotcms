using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Models.DataSetProviders;

public class DataFieldDto
{
	public string Id { get; set; }

	public string Name { get; set; }

	public FieldType FieldType { get; set; }

	public bool IsSystemField { get; set; }
}
