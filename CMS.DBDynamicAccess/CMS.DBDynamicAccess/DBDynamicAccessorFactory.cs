using System;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.DBDynamicAccess.Accessors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.DBDynamicAccess;

public class DBDynamicAccessorFactory : IDBDynamicAccessorFactory
{
	private readonly ILogger _logger;

	private readonly ILogger<DBDynamicAccessor> _accessorLogger;

	public DBDynamicAccessorFactory(ILogger<DBDynamicAccessorFactory> logger, ILogger<DBDynamicAccessor> accessorLogger)
	{
		_logger = logger;
		_accessorLogger = accessorLogger;
	}

	public async Task<IDBDynamicAccessor> CreateDbDynamicAccessor(DBDynamicAccessorOptions options)
	{
		await Task.CompletedTask;
		string connectionString = CreateDbConnectionString(options);
		if (options.DatabaseType == DynamicAccessDatabaseType.MySQL)
		{
			DynamicDbContext dbContext = new DynamicDbContext(new DbContextOptionsBuilder<DynamicDbContext>().UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21))).Options);
			return new MySQLDBDynamicAccessor(_accessorLogger, dbContext, options.DatabaseType, connectionString);
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.PostgreSql)
		{
			DynamicDbContext dbContext2 = new DynamicDbContext(new DbContextOptionsBuilder<DynamicDbContext>().UseNpgsql(connectionString).Options);
			return new PostgreSqlDBDynamicAccessor(_accessorLogger, dbContext2, options.DatabaseType, connectionString);
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.SqlServer)
		{
			DynamicDbContext dbContext3 = new DynamicDbContext(new DbContextOptionsBuilder<DynamicDbContext>().UseSqlServer(connectionString).Options);
			return new SqlServerDBDynamicAccessor(_accessorLogger, dbContext3, options.DatabaseType, connectionString);
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.Sqlite)
		{
			DynamicDbContext dbContext4 = new DynamicDbContext(new DbContextOptionsBuilder<DynamicDbContext>().UseSqlite(connectionString).Options);
			return new SqliteDBDynamicAccessor(_accessorLogger, dbContext4, options.DatabaseType, connectionString);
		}
		throw new Exception("无法创建对应的IDBDynamicAccessor");
	}

	private string CreateDbConnectionString(DBDynamicAccessorOptions options)
	{
		if (options.DatabaseType == DynamicAccessDatabaseType.MySQL)
		{
			return $"Server={options.Ip};Port={options.Port};Uid={options.UserName};Pwd={options.Password};Connection Timeout=2000;Character Set=utf8;database={options.DbName};SslMode=None;oldguids=true";
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.PostgreSql)
		{
			return $"host={options.Ip};port={options.Port};username={options.UserName};Password={options.Password};Database={options.DbName};pooling=false;";
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.SqlServer)
		{
			return $"Data Source={options.Ip},{options.Port};Database={options.DbName};User={options.UserName};Password={options.Password};pooling=false;";
		}
		if (options.DatabaseType == DynamicAccessDatabaseType.Sqlite)
		{
			return "Data Source=" + options.DbPath + ";";
		}
		throw new NotImplementedException("暂不支持" + options.DatabaseType.ToString() + "数据库");
	}
}
