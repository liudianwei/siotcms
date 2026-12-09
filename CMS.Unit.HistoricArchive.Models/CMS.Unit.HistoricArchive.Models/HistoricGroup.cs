using System;

namespace CMS.Unit.HistoricArchive.Models;

/// <summary>
/// 历史组
/// </summary>
public class HistoricGroup
{
	/// <summary>
	/// 主键id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 文件夹id
	/// </summary>
	public Guid FolderId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 归档配置
	/// </summary>
	public ArchiveSetting? ArchiveSetting { get; set; }

	/// <summary>
	/// 存储设置
	/// </summary>
	public StorageSetting? StorageSetting { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }

	/// <summary>
	/// 排序号，数值越小越靠前
	/// </summary>
	public int Sort { get; set; }
}
