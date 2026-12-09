using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 工程管理节点
/// </summary>
public class ProjectNode : TimeEntityBase
{
	/// <summary>
	/// 节点Id
	/// </summary>
	[Key]
	public long Id { get; set; }

	/// <summary>
	/// 父节点Id
	/// </summary>
	public long? ParentId { get; set; }

	/// <summary>
	/// 节点名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 工程路径
	/// </summary>
	public string? Path { get; set; }

	/// <summary>
	/// 节点类型
	/// </summary>
	public ProjectNodeType Type { get; set; }
}
