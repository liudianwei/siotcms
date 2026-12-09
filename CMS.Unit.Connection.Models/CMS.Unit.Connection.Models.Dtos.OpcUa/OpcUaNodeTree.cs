using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.OpcUa;

/// <summary>
/// OPC UA节点树
/// </summary>
public class OpcUaNodeTree
{
	/// <summary>
	/// 节点结构树
	/// </summary>
	public List<OpcUaTreeItem> Items { get; set; } = new List<OpcUaTreeItem>();

	/// <summary>
	/// 已选中的节点ID列表
	/// </summary>
	public List<string> CheckedIds { get; set; } = new List<string>();
}
