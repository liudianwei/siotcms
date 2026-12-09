using CMS.Framework.Variable;

namespace CMS.Unit.Connection.Models;

public class TableItemDetailSystemMapping
{
	/// <summary>
	/// 字段
	/// </summary>
	public string DisplayName { get; set; }

	/// <summary>
	/// 关联变量
	/// </summary>
	public string RelativeVariable { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	public VariableDataType DataType { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Order { get; set; }
}
