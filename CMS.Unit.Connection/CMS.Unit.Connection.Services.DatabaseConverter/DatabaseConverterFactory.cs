using System;
using CMS.Unit.Connection.Models.Enums;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.DatabaseConverter;

public class DatabaseConverterFactory
{
	private readonly ILogger<BaseDatabaseConverter> converterLogger;

	public DatabaseConverterFactory(ILogger<BaseDatabaseConverter> converterLogger)
	{
		this.converterLogger = converterLogger;
	}

	public IDatabaseConverter GetConverter(DatabaseType type)
	{
		return type switch
		{
			DatabaseType.MySQL => (IDatabaseConverter)new MysqlConverter(converterLogger), 
			DatabaseType.PostgreSql => new PostgresConverter(converterLogger), 
			DatabaseType.Sqlite => new SqliteConverter(converterLogger), 
			DatabaseType.SqlServer => new SqlServerConverter(converterLogger), 
			_ => throw new ArgumentException("不支持的数据库类型"), 
		};
	}
}
