using System;
using System.Collections.Generic;

namespace CMS.Unit.Alarm.DTO;

public class AlarmFolderTreeDTO : ISorted
{
	/// <summary>
	/// 报警组/文件夹ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警组/文件夹父节点ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 报警组/文件夹名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 节点类型（0文件夹；1报警组）
	/// </summary>
	public AlarmFolderTreeType NodeType { get; set; }

	/// <summary>
	/// 排序号
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 子节点
	/// </summary>
	public List<AlarmFolderTreeDTO>? Children { get; set; }
}
