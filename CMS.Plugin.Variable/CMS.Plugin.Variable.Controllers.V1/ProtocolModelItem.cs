using System.Collections.Generic;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 型号
/// </summary>
public class ProtocolModelItem : ProtocolBaseItem
{
	/// <summary>
	/// 协议
	/// </summary>
	public List<ProtocolItem> Protocols { get; set; } = new List<ProtocolItem>();
}
