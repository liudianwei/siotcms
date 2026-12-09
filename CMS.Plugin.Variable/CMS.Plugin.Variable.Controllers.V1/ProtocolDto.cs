using System.Collections.Generic;
using CMS.Framework.Variable.Protocol;

namespace CMS.Plugin.Variable.Controllers.V1;

/// <summary>
/// 协议信息
/// </summary>
public class ProtocolDto
{
	/// <summary>
	/// 协议树
	/// </summary>
	public List<ProtocolTypeItem> Tree { get; set; } = new List<ProtocolTypeItem>();

	/// <summary>
	/// 协议信息
	/// </summary>
	public Dictionary<string, ProtocolInfo> Infos { get; set; }
}
