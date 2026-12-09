namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// OPC UA节点类型
/// </summary>
public enum OpcUaNodeType
{
	/// <summary>
	/// 通道
	/// </summary>
	Tunnel = 1,
	/// <summary>
	/// 分组
	/// </summary>
	Group,
	/// <summary>
	/// 复杂变量
	/// </summary>
	Tag
}
