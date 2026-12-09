namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// 树节点类型，0=未知，1=文件夹/数据库连接，4=数据表/数据查询
/// </summary>
public enum NodeType
{
	/// <summary>
	/// Unknown
	/// </summary>
	Unknown = 0,
	/// <summary>
	/// Folder
	/// </summary>
	Folder = 1,
	/// <summary>
	/// Table，满足前端的要求
	/// </summary>
	Table = 4
}
