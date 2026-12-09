using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.Project;
using CMS.Project.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Data.Stressing;

public class DataProjectWrapperFileUnit : IProjectPackerFileUnit, IProjectUnpackerFileUnit, IProjectCleanUnit, IProjectActionWith
{
	private readonly BackupRestoreHelper backupRestoreHelper;

	private readonly IServiceProvider serviceProvider;

	public string Key => "data";

	public CMS.Project.Project Project { get; set; }

	public RestoreMode RestoreMode { get; set; }

	public bool All { get; set; }

	public DataProjectWrapperFileUnit(BackupRestoreHelper backupRestoreHelper, IServiceProvider serviceProvider)
	{
		this.backupRestoreHelper = backupRestoreHelper;
		this.serviceProvider = serviceProvider;
	}

	public async Task CleanAsync(CMS.Project.Project project, IList<string> ids)
	{
		if (ids == null)
		{
			ids = (from x in serviceProvider.GetServices<IBackupPackageFactory>()
				select x.Id).ToList();
		}
		await backupRestoreHelper.ClearAsync(ids, Project, serviceProvider, All);
	}

	public async Task PackFilesAsync(string targetPath, IList<string> ids = null)
	{
		if (ids == null)
		{
			ids = (from x in serviceProvider.GetServices<IBackupPackageFactory>()
				select x.Id).ToList();
		}
		targetPath = Path.GetFullPath(targetPath);
		await backupRestoreHelper.PackAsync(targetPath, ids, Project, serviceProvider, PackMode.Copy);
	}

	public async Task UnpackFilesAsync(string sourcePath, Predicate<string> filter = null)
	{
		sourcePath = Path.GetFullPath(sourcePath);
		await backupRestoreHelper.UnpackAsync(sourcePath, overwriteInfo: false, Project, serviceProvider, UnPackInput.Folder, RestoreMode, filter);
	}
}
