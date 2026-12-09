namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// OPC UA安全策略，0-无，1-签名，2-签名与加密
/// </summary>
public enum OpcUaSecurityPolicy
{
	/// <summary>
	/// 无
	/// </summary>
	None,
	/// <summary>
	/// 签名
	/// </summary>
	Sign,
	/// <summary>
	/// 签名与加密
	/// </summary>
	SignAndEncrypt
}
