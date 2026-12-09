using CMS.Framework.DataPipline.Models;

namespace CMS.Plugin.DataConfig.Models;

public class SetStorageConfigDTO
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
	/// 保留范围(单位): Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6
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

	public (bool, string?) Check()
	{
		if (!EnableClear)
		{
			return (true, null);
		}
		if (RetentionValue < 1)
		{
			return (false, "保留范围只支持正整数");
		}
		if (BackupBeforeClear && string.IsNullOrWhiteSpace(BackupPath))
		{
			return (false, "备份路径不能为空");
		}
		return (true, null);
	}
}
