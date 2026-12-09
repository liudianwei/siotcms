using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectAccessor
{
	ValueTask<Project?> GetProjectAsync(bool forceUpdate = false);
}
