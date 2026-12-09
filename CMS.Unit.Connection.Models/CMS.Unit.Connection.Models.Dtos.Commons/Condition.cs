using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.Commons;

/// <summary>
/// SQL中的比较条件
/// </summary>
public struct Condition
{
	/// <summary>
	/// 字段
	/// </summary>
	public string Field { get; set; }

	/// <summary>
	/// 操作符
	/// </summary>
	public OperatorType Operator { get; set; }

	/// <summary>
	/// 值
	/// </summary>
	public object? Value1 { get; set; }

	/// <summary>
	/// 值
	/// </summary>
	public object? Value2 { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="field">字段</param>
	/// <param name="operator">操作符</param>
	/// <param name="value1">值1</param>
	/// <param name="value2">值2</param>
	public Condition(string field, OperatorType @operator, object? value1, object? value2)
	{
		Field = field;
		Operator = @operator;
		Value1 = value1;
		Value2 = value2;
	}

	/// <summary>
	/// 构造函数，不需要值
	/// </summary>
	/// <param name="field">字段</param>
	/// <param name="operator">操作符</param>
	public Condition(string field, OperatorType @operator)
	{
		Field = field;
		Operator = @operator;
		Value1 = null;
		Value2 = null;
	}
}
