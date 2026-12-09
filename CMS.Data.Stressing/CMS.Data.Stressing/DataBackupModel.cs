using System.Collections.Generic;

namespace CMS.Data.Stressing;

internal class DataBackupModel
{
	public const string CurrentBackupVersion = "V1";

	public string DataSourceProviderName { get; set; }

	public List<string> IncludePackageIds { get; set; }

	public List<MigrationInfo> MigrationInfos { get; set; }

	public string BackupVersion { get; set; }
}
