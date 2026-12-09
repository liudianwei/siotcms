using System;
using System.Globalization;
using CMS.RuntimeDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace CMS.RuntimeDb.Postgres;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<RuntimeDbContext>
{
	public RuntimeDbContext CreateDbContext(string[] args)
	{
		DbContextOptionsBuilder<RuntimeDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<RuntimeDbContext>();
		dbContextOptionsBuilder.UseNpgsql<RuntimeDbContext>("Host=192.168.2.116;Port=5432;Database=postgres;Username=postgres;Password=syc123;", (Action<NpgsqlDbContextOptionsBuilder>?)((NpgsqlDbContextOptionsBuilder x) =>
		{
			x.MigrationsAssembly("CMS.RuntimeDb.Postgres");
		})).UseSnakeCaseNamingConvention<RuntimeDbContext>((CultureInfo)null);
		return new RuntimeDbContext(dbContextOptionsBuilder.Options);
	}
}
