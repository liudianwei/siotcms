using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public enum GetDataRequestFilterControls
{
	[Description("大于")]
	MaxThen,
	[Description("大于等于")]
	MaxOrEqualsThen,
	[Description("小于")]
	MinThen,
	[Description("小于等于")]
	MinOrEqualsThen,
	[Description("等于")]
	Equals,
	[Description("不等于")]
	NotEquals,
	[Description("模糊匹配")]
	Like,
	[Description("在集合中")]
	In,
	[Description("不在集合中")]
	NotIn,
	[Description("异或")]
	Xor,
	[Description("在之间")]
	Between,
	[Description("反区间")]
	ReBetween
}
