using System.ComponentModel;

namespace CMS.Unit.Connection.Models.Enums.DiagramQueries;

/// <summary>
/// 聚合方式
/// </summary>
public enum AggregationMode
{
	/// <summary>
	/// 合计
	/// </summary>
	[Description("合计")]
	Sum = 0,
	/// <summary>
	/// 平均
	/// </summary>
	[Description("平均")]
	Avg = 1,
	/// <summary>
	/// 最小值
	/// </summary>
	[Description("最小值")]
	Min = 2,
	/// <summary>
	/// 最大值
	/// </summary>
	[Description("最大值")]
	Max = 3,
	/// <summary>
	/// 计数
	/// </summary>
	[Description("计数")]
	Count = 4,
	/// <summary>
	/// 去重计数
	/// </summary>
	[Description("去重计数")]
	DistinctCount = 5,
	/// <summary>
	/// 无
	/// </summary>
	None = -1
}
