using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 工程信息
/// </summary>
public class ProjectInfo : TimeEntityBase
{
	/// <summary>
	/// 工程ID
	/// </summary>
	[Key]
	public long Id { get; set; }

	/// <summary>
	/// 工程名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 工程唯一标识
	/// </summary>
	public string Identifier { get; set; }

	/// <summary>
	/// 工程路径
	/// </summary>
	public string Path { get; set; }
}
