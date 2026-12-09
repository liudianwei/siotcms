using System;

namespace CMS.Plugin.DataConfig.Models;

public class AddAggregateTableDTO
{
	/// <summary>
	/// 文件夹id,没有则填00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid FolderId { get; set; }

	/// <summary>
	/// 关联表id
	/// </summary>
	public Guid TableId { get; set; }

	/// <summary>
	/// Unknow = 0, 文件夹 = 1, 归档表 = 2, 聚合表 = 3
	/// </summary>
	public int NodeType { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
