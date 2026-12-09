using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

public class TableItemDetailFilter
{
	/// <summary>
	/// 字段
	/// </summary>
	public string DisplayName { get; set; }

	/// <summary>
	/// 逻辑运算符
	/// </summary>
	public LogicalOperatorType LogicalOperatorType { get; set; }

	/// <summary>
	/// 右操作数
	/// </summary>
	public string? Operand { get; set; }

	/// <summary>
	/// 是否关联变量
	/// </summary>
	public bool IsVariable { get; set; }
}
