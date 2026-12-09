using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.Views.Windows;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace CMS.Supervisor.Utils;

public static class ProjectHelper
{
	public static bool Import(out string? error, ILogger logger, bool multiselect = true, bool setToCurrent = false)
	{
		error = null;
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "CMSPROJ|*.cmsproj",
			Multiselect = multiselect
		};
		if (openFileDialog.ShowDialog() == true)
		{
			try
			{
				string path = Path.Combine(AppContext.BaseDirectory, "temps");
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				List<ProjectInfo> list = new List<ProjectInfo>();
				List<ProjectInfo> list2 = new List<ProjectInfo>();
				string[] fileNames = openFileDialog.FileNames;
				foreach (string text in fileNames)
				{
					if (Path.GetExtension(text) != ".cmsproj")
					{
						error = LanguageManager.Instance.Root["Project:Upload:NoSupportFile", Array.Empty<object>()] + Path.GetFileName(text);
						return false;
					}
					ProjectInfo fileInfo = SQLiteProjectReader.ReadInfo(text);
					if (string.IsNullOrEmpty(fileInfo.Id))
					{
						error = LanguageManager.Instance.Root["Project:Upload:NoSupportProjectFile", Array.Empty<object>()];
						return false;
					}
					if (ApiService.ProjectService.ProjectInfos.Any((ProjectInfo x) => x.Id != fileInfo.Id && x.Name == fileInfo.Name))
					{
						error = LanguageManager.Instance.Root["Project:Upload:ProjectIdUsed", Array.Empty<object>()];
						return false;
					}
					if (new Version(VersionHelper.GetVersionFromAssembly()) < new Version(fileInfo.Version))
					{
						error = LanguageManager.Instance.Root["Server:Message:ProjectFileVersionNotMatch", Array.Empty<object>()];
						return false;
					}
					ProjectInfo project = ApiService.ProjectService.GetProject(fileInfo.Id);
					if (project != null)
					{
						if (project.IsCurrent && ApiService.ProcessService.Running)
						{
							error = LanguageManager.Instance.Root["Project:Upload:ServiceRunning", Array.Empty<object>()];
							return false;
						}
						list2.Add(fileInfo);
					}
					else
					{
						list.Add(fileInfo);
					}
				}
				if (list2.Count != 0)
				{
					ProjectConfict projectConfict = new ProjectConfict(list2);
					projectConfict.ShowDialog();
					if (projectConfict.Break)
					{
						return false;
					}
					list.AddRange(projectConfict.Replaces);
				}
				foreach (ProjectInfo item in list)
				{
					ApiService.ProjectService.AddProject(item.Name, item);
					if (setToCurrent)
					{
						ApiService.ProjectService.SetCurrentProject(item.Id);
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "导入工程");
				error = ex.Message;
				return false;
			}
		}
		return false;
	}
}
