using System;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Project;
using CMS.Project.Abstractions;
using CMS.Project.Annotions;
using CMS.Unit.Base.Core;
using CMS.Unit.View.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Core;

[ProductMigrator]
internal class ConfigDbProjectRuntimeMigrator : IProjectRuntimeMigrator
{
	public async Task UpgradeAsync(CMS.Project.Project project, IServiceProvider serviceProvider)
	{
		ConfigDbContext dbContext = serviceProvider.GetRequiredService<ConfigDbContext>();
		if (await (from x in dbContext.Set<ViewSettings>()
			where x.Key == "permissionMode"
			select x).FirstOrDefaultAsync() == null)
		{
			ViewSettings entity = new ViewSettings
			{
				Key = "permissionMode",
				Value = 0.ToString(),
				CreateTime = DateTime.Now,
				UpdateTime = DateTime.Now
			};
			dbContext.Set<ViewSettings>().Add(entity);
			await dbContext.SaveChangesAsync();
			await serviceProvider.GetRequiredService<IShiftMultipleLanguageService>().InitializeAsync();
		}
	}
}
