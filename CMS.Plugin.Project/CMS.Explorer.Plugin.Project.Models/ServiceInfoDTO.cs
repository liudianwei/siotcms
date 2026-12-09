using CMS.Project.Abstractions;

namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 服务信息
/// </summary>
public class ServiceInfoDTO
{
	/// <summary>
	/// 服务key
	/// </summary>
	public string Key { get; set; } = string.Empty;

	/// <summary>
	/// 服务描述
	/// </summary>
	public string Description { get; set; } = string.Empty;

	/// <summary>
	/// 服务状态
	/// </summary>
	public ProjectServiceState State { get; set; }

	/// <summary>
	/// 是否已授权
	/// </summary>
	public bool IsAuth { get; set; }
}
