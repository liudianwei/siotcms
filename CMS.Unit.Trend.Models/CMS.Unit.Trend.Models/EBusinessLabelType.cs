using System.ComponentModel;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 枚举：曲线-业务标签类型
/// </summary>
public enum EBusinessLabelType
{
	/// <summary>
	/// 文本
	/// </summary>
	[Description("Text")]
	Text = 1,
	/// <summary>
	/// 数值
	/// </summary>
	[Description("Value")]
	Value,
	/// <summary>
	/// 时间
	/// </summary>
	[Description("Time")]
	Time
}
