using CMS.Framework.DataPipline.Models;

namespace CMS.Unit.HistoricArchive.Models;

/// <summary>
/// 存储设置
/// </summary>
public class StorageSetting
{
	/// <summary>
	/// 是否启用数据清除
	/// </summary>
	public bool EnableClear { get; set; }

	/// <summary>
	/// 保留范围(值)
	/// </summary>
	public int RetentionValue { get; set; }

	/// <summary>
	/// 保留范围(单位)
	/// </summary>
	public TimeUnit RetentionUnit { get; set; }

	/// <summary>
	/// 清除前备份
	/// </summary>
	public bool BackupBeforeClear { get; set; }

	/// <summary>
	/// 备份路径
	/// </summary>
	public string? BackupPath { get; set; }
}
