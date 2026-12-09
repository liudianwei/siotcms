using System.ComponentModel.DataAnnotations.Schema;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

/// <summary>
/// 互联项
/// </summary>
public class ConnectionItem
{
	public long Id { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 互联类型
	/// </summary>
	public ConnectionType ConnectionType { get; set; }

	/// <summary>
	/// 数据库类型
	/// </summary>
	public DatabaseType DatabaseType { get; set; }

	/// <summary>
	/// 验证
	/// </summary>
	public AuthenticationType AuthenticationType { get; set; }

	/// <summary>
	/// 服务器
	/// </summary>
	public string? Server { get; set; }

	/// <summary>
	/// 端口
	/// </summary>
	public int? Port { get; set; }

	/// <summary>
	/// 数据库\初始数据库
	/// </summary>
	public string? Database { get; set; }

	/// <summary>
	/// 数据库文件
	/// </summary>
	public string? DatabasePath { get; set; }

	/// <summary>
	/// 用户名
	/// </summary>
	public string? UserName { get; set; }

	/// <summary>
	/// 密码
	/// </summary>
	public string? Password { get; set; }

	/// <summary>
	/// 状态
	/// </summary>
	public StatusType Status { get; set; }

	/// <summary>
	/// 动态参数，如mqtt配置和slm配置
	/// </summary>
	[Column(TypeName = "json")]
	public string? ConfigParams { get; set; }

	/// <summary>
	/// 扩展参数
	/// </summary>
	[Column(TypeName = "json")]
	public string? ExtendParams { get; set; }
}
