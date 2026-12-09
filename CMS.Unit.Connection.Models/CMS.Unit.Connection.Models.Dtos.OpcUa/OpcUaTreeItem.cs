using System.Collections.Generic;
using CMS.Framework.Variable;

namespace CMS.Unit.Connection.Models.Dtos.OpcUa;

/// <summary>
/// OPC UA树节点
/// </summary>
public class OpcUaTreeItem
{
	/// <summary>
	/// ID，{节点类型}-{原始ID}
	/// </summary>
	public string Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 通道类型
	/// </summary>
	public VariableType Type { get; set; }

	/// <summary>
	/// 子节点列表
	/// </summary>
	public List<OpcUaTreeItem> Children { get; set; } = new List<OpcUaTreeItem>();
}
