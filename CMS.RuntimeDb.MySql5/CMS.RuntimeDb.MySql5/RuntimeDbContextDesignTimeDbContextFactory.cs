using System;
using System.Globalization;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace CMS.RuntimeDb.MySql5;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<RuntimeDbContext>
{
	public RuntimeDbContext CreateDbContext(string[] args)
	{
		string connectionString = "server=192.168.1.101;port=3306;userid=root;password=Syc123456.;database=cms2_efcore_history;characterset=utf8mb4";
		ServerVersion serverVersion = ServerVersion.Create(Version.Parse("8.0.27"), ServerType.MySql);
		DbContextOptionsBuilder<RuntimeDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<RuntimeDbContext>();
		dbContextOptionsBuilder.UseMySql<RuntimeDbContext>(connectionString, serverVersion, (Action<MySqlDbContextOptionsBuilder>)((MySqlDbContextOptionsBuilder x) =>
		{
			x.MigrationsAssembly("CMS.RuntimeDb.MySql5");
		})).UseSnakeCaseNamingConvention<RuntimeDbContext>((CultureInfo)null);
		return new RuntimeDbContext(dbContextOptionsBuilder.Options);
	}
}
