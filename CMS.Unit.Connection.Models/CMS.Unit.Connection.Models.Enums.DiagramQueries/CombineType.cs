using System.ComponentModel;

namespace CMS.Unit.Connection.Models.Enums.DiagramQueries;

/// <summary>
/// 筛选器的合并类型
/// </summary>
public enum CombineType
{
	/// <summary>
	/// 空
	/// </summary>
	[Description("空")]
	None,
	/// <summary>
	/// 与
	/// </summary>
	[Description("与")]
	And,
	/// <summary>
	/// 或
	/// </summary>
	[Description("或")]
	Or,
	/// <summary>
	/// 非
	/// </summary>
	[Description("非")]
	Not
}
