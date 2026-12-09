using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.Services;

public class ProjectService
{
	private readonly ILogger<ProjectService> logger;

	public string ProjectPath => Path.Combine(AppContext.BaseDirectory, "projects");

	public ConcurrentDictionary<string, ProjectInfo> Projects { get; } = new ConcurrentDictionary<string, ProjectInfo>();

	public IEnumerable<ProjectInfo> ProjectInfos => Projects.Values;

	public ProjectInfo? CurrentProject => ProjectInfos.FirstOrDefault((ProjectInfo x) => x.IsCurrent);

	public ProjectService(ILogger<ProjectService> logger)
	{
		LoadFromDirectory();
		this.logger = logger;
	}

	public ProjectInfo? GetProject(string projectId)
	{
		if (!Projects.ContainsKey(projectId))
		{
			return null;
		}
		return Projects[projectId];
	}

	public bool SetCurrentProject(string projectId)
	{
		if (Projects.TryGetValue(projectId, out ProjectInfo value))
		{
			foreach (ProjectInfo item in ProjectInfos.Where((ProjectInfo x) => x.IsCurrent))
			{
				item.IsCurrent = false;
			}
			value.IsCurrent = true;
			File.WriteAllText(Path.Combine(ProjectPath, "current"), value.Id);
			return true;
		}
		return false;
	}

	public void AddProject(string projectName, string projectFilePath)
	{
		ProjectInfo addProjectInfo = SQLiteProjectReader.ReadInfo(projectFilePath);
		AddProject(projectName, addProjectInfo);
	}

	public void AddProject(string projectName, ProjectInfo addProjectInfo)
	{
		if (addProjectInfo.Path.StartsWith(ProjectPath))
		{
			throw new InvalidOperationException("Project already exists");
		}
		if (Projects.TryGetValue(addProjectInfo.Id, out ProjectInfo value))
		{
			addProjectInfo.IsCurrent = value.IsCurrent;
			MoveToHistory(value.Name, value.Path);
		}
		string newProjectFilePath = GetNewProjectFilePath(projectName);
		if (File.Exists(newProjectFilePath))
		{
			ProjectInfo projectInfo = ProjectInfos.FirstOrDefault((ProjectInfo x) => x.Path == newProjectFilePath);
			if (projectInfo != null)
			{
				Projects.TryRemove(projectInfo.Id, out ProjectInfo _);
			}
			MoveToHistory(projectName, newProjectFilePath);
		}
		logger.LogInformation("ProjectPath:{projectPath}, new:{new} -> target:{target}", ProjectPath, newProjectFilePath, addProjectInfo.Path);
		File.Copy(addProjectInfo.Path, newProjectFilePath, overwrite: true);
		addProjectInfo.Path = newProjectFilePath;
		Projects.AddOrUpdate(addProjectInfo.Id, addProjectInfo, (string key, ProjectInfo oldValue) => addProjectInfo);
	}

	private void MoveToHistory(string projectName, string projectFilePath)
	{
		if (File.Exists(projectFilePath))
		{
			string newHistoryProjectFilePath = GetNewHistoryProjectFilePath(projectName);
			File.Move(projectFilePath, newHistoryProjectFilePath, overwrite: true);
		}
	}

	public void DeleteProject(string projectId)
	{
		if (Projects.Remove(projectId, out var value) && value != null && File.Exists(value.Path))
		{
			File.Delete(value.Path);
		}
	}

	private void LoadFromDirectory()
	{
		if (Directory.Exists(ProjectPath))
		{
			string text = null;
			if (File.Exists(Path.Combine(ProjectPath, "current")))
			{
				text = File.ReadAllText(Path.Combine(ProjectPath, "current"));
			}
			string[] files = Directory.GetFiles(ProjectPath, "*.cmsproj");
			foreach (string projectFilePath in files)
			{
				try
				{
					ProjectInfo info = SQLiteProjectReader.ReadInfo(projectFilePath);
					info.IsCurrent = text != null && text == info.Id;
					Projects.AddOrUpdate(info.Id, info, (string key, ProjectInfo oldValue) => info);
				}
				catch
				{
				}
			}
		}
		else
		{
			Directory.CreateDirectory(ProjectPath);
		}
	}

	private string GetNewProjectFilePath(string projectName)
	{
		if (!projectName.EndsWith(".cmsproj"))
		{
			projectName += ".cmsproj";
		}
		return Path.Combine(ProjectPath, projectName);
	}

	private string GetNewHistoryProjectFilePath(string projectName)
	{
		string text = Path.Combine(ProjectPath, "history");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		if (!projectName.EndsWith(".cmsproj"))
		{
			projectName += ".cmsproj";
		}
		return Path.Combine(text, $"{DateTime.Now:yyyyMMdd_HHmmss}_{projectName}");
	}
}
