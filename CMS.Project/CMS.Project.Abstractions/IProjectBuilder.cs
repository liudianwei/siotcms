using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectBuilder
{
	Task<Project> BuildAsync(string path, string name);

	IProjectBuilder SetPassword(string password);

	IProjectBuilder CopyFrom(Project project);
}
