using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public enum GetDataRequestOperators
{
	[Description("相加")]
	Add,
	[Description("相减")]
	Sub,
	[Description("相乘")]
	Mul,
	[Description("相除")]
	Div,
	[Description("%")]
	Mod,
	[Description("位或")]
	BitOr,
	[Description("位与")]
	BitAnd,
	[Description("位异或")]
	BitXor,
	[Description("位左移")]
	Sftl,
	[Description("位右移")]
	Sftr
}
