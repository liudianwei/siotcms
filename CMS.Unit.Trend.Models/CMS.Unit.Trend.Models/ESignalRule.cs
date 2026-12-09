using System.ComponentModel;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 枚举：信号-判断规则
/// </summary>
public enum ESignalRule
{
	/// <summary>
	/// 变真
	/// </summary>
	[Description("BeTrue")]
	BeTrue = 1,
	/// <summary>
	/// 变假
	/// </summary>
	[Description("BeFalse")]
	BeFalse,
	/// <summary>
	/// 真假变化
	/// </summary>
	[Description("TrueFalseChanged")]
	TrueFalseChanged,
	/// <summary>
	/// 值变化
	/// </summary>
	[Description("ValueChanged")]
	ValueChanged
}
