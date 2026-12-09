using System;
using System.Threading.Tasks;

namespace CMS.Project.Abstractions;

public interface IProjectFile
{
	Task CreateAsync(string projectFilePath, ProjectInfo newInfo);

	Task UpgradeAsync(string projectFilePath);

	Task DeleteAsync(string projectFilePath);

	Task<Project> GetProjectAsync(string projectFilePath);

	Task<ProjectInfo> GetProjectInfoAsync(string projectFilePath);

	Task UpdateProjectInfoAsync(string projectFilePath, ProjectInfo newInfo);

	Task<DateTime> GetCreateTimeAsync(string projectFilePath);

	Task<DateTime> GetUpdateTimeAsync(string projectFilePath);

	Task GenerateNewProjectIDAsync(string projectFilePath);

	Task<string?> GetPasswordAsync(string projectFilePath);

	Task SetPasswordAsync(string projectFilePath, string? password);

	Task<bool> CheckPasswordAsync(string projectFilePath, string? password);
}
