using System;
using System.IO;
using System.Threading.Tasks;
using CMS.Project.Abstractions;

namespace CMS.Project;

public class ProjectBuilder : IProjectBuilder
{
	private readonly IProjectFile _projectFile;

	public ProjectInfo Info { get; set; }

	public Project? CopySource { get; private set; }

	public string? Password { get; private set; }

	public ProjectBuilder(IProjectFile projectFile)
	{
		_projectFile = projectFile;
		Info = ProjectInfo.NewInfo();
	}

	public async Task<Project> BuildAsync(string path, string name)
	{
		if (!Path.IsPathRooted(path))
		{
			path = Path.Combine(AppContext.BaseDirectory, path);
		}
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		string projectFilePath = ProjectConsts.GetProjectFilePath(path, name);
		if (File.Exists(projectFilePath))
		{
			throw new ArgumentException(projectFilePath + " is exist");
		}
		return await InitProjectFileAsync(projectFilePath);
	}

	public IProjectBuilder SetPassword(string password)
	{
		Password = password;
		return this;
	}

	public IProjectBuilder CopyFrom(Project project)
	{
		if (!File.Exists(project.FilePath))
		{
			throw new FileNotFoundException(project.FilePath);
		}
		CopySource = project;
		return this;
	}

	private async Task<Project> InitProjectFileAsync(string projectFilePath)
	{
		if (CopySource == null)
		{
			await _projectFile.CreateAsync(projectFilePath, Info);
		}
		else
		{
			File.Copy(CopySource.FilePath, projectFilePath);
			await _projectFile.UpdateProjectInfoAsync(projectFilePath, Info);
		}
		return new Project(projectFilePath, Info);
	}
}
