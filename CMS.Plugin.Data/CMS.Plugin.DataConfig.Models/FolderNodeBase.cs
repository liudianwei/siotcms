using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Plugin.DataConfig.Models;

public abstract class FolderNodeBase
{
	public string? Name { get; set; }

	/// <summary>
	/// Unknow = 0, 文件夹 = 1, 归档表 = 2, 聚合表 = 3
	/// </summary>
	public NodeType NodeType { get; set; }

	public int Sort { get; set; }

	public bool Enable { get; set; }

	/// <summary>
	/// 重命名 = 1, 编辑 = 2, 创建副本 = 3, 删除 = 4, 启用 = 5, 停用 = 6, 数据备份 = 7, 数据清除 = 8
	/// </summary>
	public int[]? Operations { get; set; }

	/// <summary>
	/// 归档表: 实时缓存 = 1, 储存设置 = 2, 归档触发 = 3, 字段设置 = 4
	/// 聚合表: 储存设置 = 2, 聚合触发 = 3, 字段配置 = 4
	/// </summary>
	public int[]? Functions { get; set; }

	public FilingTableTypes? TableTypes { get; set; }
}
