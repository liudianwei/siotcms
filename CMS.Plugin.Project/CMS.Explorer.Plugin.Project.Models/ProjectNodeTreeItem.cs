using System.Collections.Generic;

namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 工程树节点
/// </summary>
public class ProjectNodeTreeItem : ProjectNode
{
	/// <summary>
	/// 子项
	/// </summary>
	public List<ProjectNodeTreeItem> Child { get; set; } = new List<ProjectNodeTreeItem>();

	/// <summary>
	/// 文件可用状态
	/// </summary>
	public bool FileAvailableState { get; set; }

	/// <summary>
	/// CMS工程版本号
	/// </summary>
	public string? Version { get; set; }

	/// <summary>
	/// 是否有密码
	/// </summary>
	public bool HasPassword { get; set; }
}
