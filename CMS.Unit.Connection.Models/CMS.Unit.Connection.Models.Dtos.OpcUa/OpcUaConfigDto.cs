using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.OpcUa;

/// <summary>
/// OPC UA服务端配置
/// </summary>
public class OpcUaConfigDto
{
	/// <summary>
	/// 安全策略：无
	/// </summary>
	public bool None { get; set; }

	/// <summary>
	/// 是否启用Basic128Rsa15
	/// </summary>
	public bool Basic128Rsa15 { get; set; }

	/// <summary>
	/// Basic128Rsa15的安全策略
	/// </summary>
	public OpcUaSecurityPolicy Basic128Rsa15Mode { get; set; }

	/// <summary>
	///  是否启用Basic256
	/// </summary>
	public bool Basic256 { get; set; }

	/// <summary>
	/// Basic256的安全策略
	/// </summary>
	public OpcUaSecurityPolicy Basic256Mode { get; set; }

	/// <summary>
	/// 是否启用Basic256Sha256
	/// </summary>
	public bool Basic256Sha256 { get; set; }

	/// <summary>
	/// Basic256Sha256的安全策略
	/// </summary>
	public OpcUaSecurityPolicy Basic256Sha256Mode { get; set; }

	/// <summary>
	/// 匿名访问
	/// </summary>
	public bool AnonymousIsEnable { get; set; }
}
