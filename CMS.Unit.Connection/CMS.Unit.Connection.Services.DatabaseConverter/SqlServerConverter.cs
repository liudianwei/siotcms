using System;
using System.Collections.Generic;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.Unit.Connection.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public class SqlServerConverter : BaseDatabaseConverter
{
	public SqlServerConverter(ILogger<BaseDatabaseConverter> logger)
		: base(logger)
	{
	}

	public override void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
		foreach (DBTableField field in fields)
		{
			if (!values.ContainsKey(field.FieldName))
			{
				continue;
			}
			object obj = values[field.FieldName];
			if (obj != null)
			{
				string text = obj.ToString();
				if (field.FieldType == "bit")
				{
					values[field.FieldName] = (bool.Parse(text) ? 1 : 0);
				}
				else if (field.FieldType == "tinyint" || field.FieldType == "smallint" || field.FieldType == "int" || field.FieldType == "bigint")
				{
					values[field.FieldName] = long.Parse(text);
				}
				else if (field.FieldType == "decimal" || field.FieldType == "numeric" || field.FieldType == "float" || field.FieldType == "real" || field.FieldType == "money" || field.FieldType == "smallmoney")
				{
					values[field.FieldName] = decimal.Parse(text);
				}
				else if (field.FieldType == "date" || field.FieldType == "time" || field.FieldType == "datetime" || field.FieldType == "datetime2" || field.FieldType == "smalldatetime" || field.FieldType == "datetimeoffset")
				{
					values[field.FieldName] = DateTime.Parse(text);
				}
			}
		}
	}

	protected override DynamicAccessDatabaseType GetDatabaseType()
	{
		return DynamicAccessDatabaseType.SqlServer;
	}
}
