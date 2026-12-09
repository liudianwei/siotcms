using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project;

public class ProjectUnpacker : ProjectWorker, IProjectUnpacker, IProjectWorker
{
	public const string IdFile = "id";

	public ProjectUnpacker(IServiceScopeFactory serviceScopeFactory)
		: base(serviceScopeFactory)
	{
	}

	public async Task<bool> CheckFileMatch(string sourceFilePath)
	{
		if (Project == null)
		{
			throw new ArgumentNullException("Project");
		}
		if (!File.Exists(sourceFilePath))
		{
			throw new FileNotFoundException(sourceFilePath);
		}
		if (Path.GetExtension(sourceFilePath) != ".cmsbak")
		{
			throw new ArgumentException(Path.GetExtension(sourceFilePath) + " is invalid");
		}
		string tempDirectoryPath = ProjectConsts.GetTempDirectoryPath();
		Directory.CreateDirectory(tempDirectoryPath);
		ZipFile.ExtractToDirectory(sourceFilePath, tempDirectoryPath);
		string text = Directory.GetFiles(tempDirectoryPath, "*.cmsproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
		if (text == null)
		{
			string path = Path.Combine(tempDirectoryPath, "id");
			if (File.Exists(path))
			{
				return File.ReadAllText(path) == Project.Info.Id;
			}
			throw new InvalidDataException(Path.GetFileName(sourceFilePath) + " is invalid backup file");
		}
		return ((await ServiceProvider.GetRequiredService<IProjectFile>().GetProjectInfoAsync(text)) ?? throw new InvalidDataException(Path.GetFileName(sourceFilePath) + " is invalid backup file")).Id == Project.Info.Id;
	}

	public Task UnpackAsync(string sourceFilePath, Predicate<string>? filter = null)
	{
		return UnpackAsync(sourceFilePath, overwriteInfo: false);
	}

	public async Task UnpackAsync(string sourceFilePath, bool overwriteInfo, Predicate<string>? filter = null)
	{
		if (Project == null)
		{
			throw new ArgumentNullException("Project");
		}
		if (!File.Exists(sourceFilePath))
		{
			throw new FileNotFoundException(sourceFilePath);
		}
		if (Path.GetExtension(sourceFilePath) != ".cmsbak")
		{
			throw new ArgumentException(Path.GetExtension(sourceFilePath) + " is invalid");
		}
		string tempDirectoryPath = ProjectConsts.GetTempDirectoryPath();
		Directory.CreateDirectory(tempDirectoryPath);
		ZipFile.ExtractToDirectory(sourceFilePath, tempDirectoryPath);
		ServiceProvider.GetRequiredService<IProjectFile>();
		List<IProjectUnpackerFileUnit> list = ServiceProvider.GetRequiredService<IEnumerable<IProjectUnpackerFileUnit>>().Distinct().ToList();
		foreach (IProjectUnpackerFileUnit item in list)
		{
			if (item is IProjectActionWith projectActionWith)
			{
				projectActionWith.Project = Project;
			}
		}
		Dictionary<string, string> sourceDirs = Directory.GetDirectories(tempDirectoryPath, "*", SearchOption.TopDirectoryOnly).ToDictionary((string x) => Path.GetFileName(x), (string x) => x);
		foreach (IProjectUnpackerFileUnit item2 in list)
		{
			if (sourceDirs.ContainsKey(item2.Key))
			{
				await item2.UnpackFilesAsync(sourceDirs[item2.Key], filter);
			}
		}
	}
}
