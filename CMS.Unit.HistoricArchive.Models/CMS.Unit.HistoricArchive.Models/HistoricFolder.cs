using System;

namespace CMS.Unit.HistoricArchive.Models;

/// <summary>
/// 文件夹
/// </summary>
public class HistoricFolder
{
	/// <summary>
	/// 主键id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 排序号，数值越小越靠前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }
}
