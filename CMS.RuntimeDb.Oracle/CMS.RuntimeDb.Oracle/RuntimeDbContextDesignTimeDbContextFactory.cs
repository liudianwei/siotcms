using System;
using System.Globalization;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Oracle.EntityFrameworkCore.Infrastructure;

namespace CMS.RuntimeDb.Oracle;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<RuntimeDbContext>
{
	public RuntimeDbContext CreateDbContext(string[] args)
	{
		string connectionString = "Data Source=127.0.0.1,1521;User Id=sys;Password=123456;Pooling=False;DBA Privilege=SYSDBA;";
		DbContextOptionsBuilder<RuntimeDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<RuntimeDbContext>();
		dbContextOptionsBuilder.UseOracle<RuntimeDbContext>(connectionString, (Action<OracleDbContextOptionsBuilder>?)((OracleDbContextOptionsBuilder x) =>
		{
			x.MigrationsAssembly("CMS.RuntimeDb.Oracle");
		})).UseSnakeCaseNamingConvention<RuntimeDbContext>((CultureInfo)null);
		return new RuntimeDbContext(dbContextOptionsBuilder.Options);
	}
}
