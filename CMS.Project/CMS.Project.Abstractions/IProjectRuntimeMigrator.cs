using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectRuntimeMigrator
{
	Task UpgradeAsync(Project project, IServiceProvider serviceProvider);
}
