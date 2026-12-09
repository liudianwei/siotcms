using System.Collections.Generic;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.Unit.Connection.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public class SqliteConverter : BaseDatabaseConverter
{
	public SqliteConverter(ILogger<BaseDatabaseConverter> logger)
		: base(logger)
	{
	}

	public override void ConvertInsertValues(List<DBTableField> fields, IDictionary<string, object?> values)
	{
	}

	protected override DynamicAccessDatabaseType GetDatabaseType()
	{
		return DynamicAccessDatabaseType.Sqlite;
	}
}
