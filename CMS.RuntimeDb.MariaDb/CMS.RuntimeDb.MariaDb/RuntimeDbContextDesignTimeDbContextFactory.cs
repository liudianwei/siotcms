using System;
using System.Globalization;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace CMS.RuntimeDb.MariaDb;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<RuntimeDbContext>
{
	public RuntimeDbContext CreateDbContext(string[] args)
	{
		string connectionString = "server=192.168.1.93;port=3307;userid=root;password=123456;database=cms2_efcore_history;characterset=utf8mb4";
		ServerVersion serverVersion = ServerVersion.Create(Version.Parse("10.0.0"), ServerType.MariaDb);
		DbContextOptionsBuilder<RuntimeDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<RuntimeDbContext>();
		dbContextOptionsBuilder.UseMySql<RuntimeDbContext>(connectionString, serverVersion, (Action<MySqlDbContextOptionsBuilder>)((MySqlDbContextOptionsBuilder x) =>
		{
			x.MigrationsAssembly("CMS.RuntimeDb.MariaDb");
		})).UseSnakeCaseNamingConvention<RuntimeDbContext>((CultureInfo)null);
		return new RuntimeDbContext(dbContextOptionsBuilder.Options);
	}
}
