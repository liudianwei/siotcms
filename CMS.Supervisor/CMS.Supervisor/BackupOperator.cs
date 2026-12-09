using System.Collections.Generic;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;

namespace CMS.Supervisor;

internal sealed class BackupOperator : IBackupOperator
{
	public string? BackupAll()
	{
		ProjectInfo currentProject = ApiService.ProjectService.CurrentProject;
		if (currentProject == null)
		{
			return null;
		}
		return ProjectDataApi.BackupCore(currentProject.Id, true, new List<string>(0), true).FilePath;
	}

	public ProjectInfo? GetCurrentProject()
	{
		ProjectService projectService = ApiService.ProjectService;
		if (projectService == null)
		{
			return null;
		}
		return projectService.CurrentProject;
	}

	public void ShowToast(string title, string content)
	{
		App.ToastNotification(title, content);
	}
}
