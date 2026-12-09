using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.Plugin.Data.Hubs;

public class DataFormatter
{
	public string FieldName { get; set; }

	public DataFormats? Format { get; set; }

	public string? TimeFormat { get; set; }

	public MigratorTypeInfo Info { get; set; }
}
