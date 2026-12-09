using System;

namespace CMS.Unit.HistoricArchive.Models;

/// <summary>
/// 变量归档映射
/// </summary>
public class VarArchiveMapping
{
	/// <summary>
	/// 主键id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 变量id
	/// </summary>
	public long VarId { get; set; }

	/// <summary>
	/// 是否关联组
	/// </summary>
	public bool MapToHistoricGroup { get; set; }

	/// <summary>
	/// 关联组id
	/// </summary>
	public Guid HistoricGroupId { get; set; }

	/// <summary>
	/// 归档配置
	/// </summary>
	public ArchiveSetting? ArchiveSetting { get; set; }
}
