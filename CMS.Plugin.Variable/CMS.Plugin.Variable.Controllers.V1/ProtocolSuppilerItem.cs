using System.Collections.Generic;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 厂家
/// </summary>
public class ProtocolSuppilerItem : ProtocolBaseItem
{
	/// <summary>
	/// 型号
	/// </summary>
	public List<ProtocolModelItem> Models { get; set; } = new List<ProtocolModelItem>();
}
