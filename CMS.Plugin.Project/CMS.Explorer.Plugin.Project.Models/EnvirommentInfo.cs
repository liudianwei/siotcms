namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 环境信息
/// </summary>
public class EnvirommentInfo
{
	/// <summary>
	/// id
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 环境信息
	/// </summary>
	public string Enviromment { get; set; }

	/// <summary>
	/// ip地址
	/// </summary>
	public string IpAddress { get; set; }

	/// <summary>
	/// 端口
	/// </summary>
	public ushort Port { get; set; }
}
