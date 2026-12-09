using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CMS.ConfigDb;

public class RuntimeDbContextDesignTimeDbContextFactory : IDesignTimeDbContextFactory<ConfigDbContext>
{
	public ConfigDbContext CreateDbContext(string[] args)
	{
		DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
		dbContextOptionsBuilder.UseSqlite("Data source=a.db").UseSnakeCaseNamingConvention();
		return new ConfigDbContext(dbContextOptionsBuilder.Options);
	}
}
