using System;
using System.Collections.Generic;

namespace CMS.Plugin.HistoricArchive.Models;

public class HistoricArchiveNodeDTO
{
	/// <summary>
	/// 主键id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 1 = 文件夹, 2 = 历史组
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 子节点
	/// </summary>
	public IEnumerable<HistoricArchiveNodeDTO>? Children { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }

	/// <summary>
	/// 排序号，数值越小越靠前
	/// </summary>
	public int Sort { get; set; }
}
