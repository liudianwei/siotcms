using System.ComponentModel;

namespace CMS.Unit.Connection.Models.Enums.Apis;

/// <summary>
/// 数据类型
/// </summary>
public enum DataType
{
	[Description("int")]
	Int,
	[Description("float")]
	Float,
	[Description("string")]
	String,
	[Description("boolean")]
	Boolean,
	[Description("array")]
	Array,
	[Description("object")]
	Object
}
