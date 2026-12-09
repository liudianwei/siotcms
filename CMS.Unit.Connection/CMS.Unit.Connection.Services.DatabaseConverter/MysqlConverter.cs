using System.Collections.Generic;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.Unit.Connection.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public class MysqlConverter : BaseDatabaseConverter
{
	public MysqlConverter(ILogger<BaseDatabaseConverter> logger)
		: base(logger)
	{
	}

	public override void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
		foreach (DBTableField field in fields)
		{
			if (values.ContainsKey(field.FieldName))
			{
				object obj = values[field.FieldName];
				if (obj != null && ((string)obj == "true" || (string)obj == "false") && field.FieldType != "varchar" && field.FieldType != "text" && field.FieldType != "mediumtext" && field.FieldType != "longtext")
				{
					values[field.FieldName] = (((string)obj == "true") ? 1 : 0);
				}
			}
		}
	}

	protected override DynamicAccessDatabaseType GetDatabaseType()
	{
		return DynamicAccessDatabaseType.MySQL;
	}
}
