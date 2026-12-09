using System.Collections.Generic;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Abstractions;

public class MigrateFillingField : MigrateTableField
{
	public MigrateFillingField(string? id, string? name, FieldType fieldType, IEnumerable<IDataMigrationProvider> dataMigrationProviders, string tableId)
		: base(id, name, fieldType, dataMigrationProviders, tableId)
	{
	}

	public static MigrateFillingField From(FilingTableField field, IEnumerable<IDataMigrationProvider> dataMigrationProviders, string tableId)
	{
		return DataMigratorHelper.ConvertToMig(field, dataMigrationProviders, tableId);
	}

	public static MigrateFillingField From(AggregateTableField field, IEnumerable<IDataMigrationProvider> dataMigrationProviders, string tableId)
	{
		return DataMigratorHelper.ConvertToMig(field, dataMigrationProviders, tableId);
	}
}
