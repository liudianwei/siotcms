using System.Collections.Generic;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 类型
/// </summary>
public class ProtocolTypeItem
{
	/// <summary>
	/// 类型
	/// </summary>
	public string Type { get; set; } = string.Empty;

	/// <summary>
	/// 厂家
	/// </summary>
	public List<ProtocolSuppilerItem> Suppilers { get; set; } = new List<ProtocolSuppilerItem>();
}
