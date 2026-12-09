using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectCleanUnit
{
	Task CleanAsync(Project project, IList<string> ids);
}
