namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// 操作符类型
/// </summary>
public enum OperatorType
{
	Equal = 1,
	NotEqual,
	GreaterThan,
	GreaterThanOrEqual,
	LessThan,
	LessThanOrEqual,
	IsNull,
	IsNotNull,
	Between,
	ReBetween,
	Like
}
