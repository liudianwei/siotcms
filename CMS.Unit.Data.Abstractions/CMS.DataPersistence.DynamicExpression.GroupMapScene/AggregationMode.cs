using System;
using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

[Flags]
public enum AggregationMode
{
	[Description("合计")]
	Sum = 0,
	[Description("平均")]
	Avg = 1,
	[Description("最小值")]
	Min = 2,
	[Description("最大值")]
	Max = Avg | Min,
	[Description("计数")]
	Count = 4,
	[Description("去重计数")]
	DistintCount = Avg | Count,
	[Description("第一个值")]
	First = Min | Count,
	[Description("最后一个值")]
	Last = Max | Count,
	[Description("原值")]
	None = -1
}
