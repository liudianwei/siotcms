namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 下发内容
/// </summary>
public enum DownloadType
{
	/// <summary>
	/// 工程文件
	/// </summary>
	ProjectFile = 1,
	/// <summary>
	/// 数据库备份
	/// </summary>
	DatabaseBackup,
	/// <summary>
	/// 工程文件及数据库备份
	/// </summary>
	ProjectFileAndDatabaseBackup
}
