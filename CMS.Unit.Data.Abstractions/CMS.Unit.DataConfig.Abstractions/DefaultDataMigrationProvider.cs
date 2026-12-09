using FastBIRe;

namespace CMS.Unit.DataConfig.Abstractions;

public class DefaultDataMigrationProvider : IDataMigrationProvider
{
	public string TableId { get; }

	public string FieldName { get; }

	public string Type { get; }

	public DefaultDataMigrationProvider(string tableId, string fieldName, string type)
	{
		TableId = tableId;
		FieldName = fieldName;
		Type = type;
	}

	public void Modify(string tableName, TableColumnDefine define)
	{
		if (tableName == TableId && define.Field == FieldName)
		{
			define.Type = Type;
		}
	}
}
