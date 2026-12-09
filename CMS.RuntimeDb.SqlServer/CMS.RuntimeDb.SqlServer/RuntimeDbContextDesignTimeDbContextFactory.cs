using System;
using System.Globalization;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CMS.RuntimeDb.SqlServer;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<RuntimeDbContext>
{
	public RuntimeDbContext CreateDbContext(string[] args)
	{
		string connectionString = "Data Source=192.168.1.101,1433;Initial Catalog='master';User Id=sa;Password=Syc123456.;TrustServerCertificate=true;";
		DbContextOptionsBuilder<RuntimeDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<RuntimeDbContext>();
		dbContextOptionsBuilder.UseSqlServer<RuntimeDbContext>(connectionString, (Action<SqlServerDbContextOptionsBuilder>?)((SqlServerDbContextOptionsBuilder x) =>
		{
			x.MigrationsAssembly("CMS.RuntimeDb.SqlServer");
		})).UseSnakeCaseNamingConvention<RuntimeDbContext>((CultureInfo)null);
		return new RuntimeDbContext(dbContextOptionsBuilder.Options);
	}
}
