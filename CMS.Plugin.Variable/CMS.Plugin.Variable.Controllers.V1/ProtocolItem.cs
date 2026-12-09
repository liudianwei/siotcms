namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 协议
/// </summary>
public class ProtocolItem : ProtocolBaseItem
{
	/// <summary>
	/// 是否展示
	/// </summary>
	public bool IsShow { get; set; }

	/// <summary>
	/// 索引
	/// </summary>
	public string Index { get; set; } = string.Empty;

	/// <summary>
	/// 支持信息
	/// </summary>
	public string SupportDesc { get; set; } = string.Empty;
}
