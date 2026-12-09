using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Project;

public class ProjectPacker : ProjectWorker, IProjectPacker, IProjectWorker, IProjectPackerAllable
{
	public bool All { get; set; }

	public ProjectPacker(IServiceScopeFactory serviceScopeFactory)
		: base(serviceScopeFactory)
	{
	}

	public async Task<string> PackAsync(string outputPath, IList<string>? ids = null)
	{
		if (Project == null)
		{
			throw new ArgumentNullException("Project");
		}
		if (!Directory.Exists(outputPath))
		{
			Directory.CreateDirectory(outputPath);
		}
		string tempPath = ProjectConsts.GetTempDirectoryPath();
		Directory.CreateDirectory(tempPath);
		ProjectInfo projectInfo = await ServiceProvider.GetRequiredService<IProjectFile>().GetProjectInfoAsync(Project.FilePath);
		File.WriteAllText(Path.Combine(tempPath, "id"), projectInfo.Id.ToString());
		List<IProjectPackerFileUnit> list = ServiceProvider.GetRequiredService<IEnumerable<IProjectPackerFileUnit>>().Distinct().ToList();
		foreach (IProjectPackerFileUnit item in list)
		{
			if (item is IProjectActionWith projectActionWith)
			{
				projectActionWith.Project = Project;
				projectActionWith.All = All;
			}
			await item.PackFilesAsync(tempPath, ids);
		}
		string text = Path.Combine(outputPath, $"{Project.Name}_{DateTime.Now:yyyyMMddhhmmss}{".cmsbak"}");
		ZipFile.CreateFromDirectory(tempPath, text, CompressionLevel.Optimal, includeBaseDirectory: false);
		Directory.Delete(tempPath, recursive: true);
		return text;
	}
}
