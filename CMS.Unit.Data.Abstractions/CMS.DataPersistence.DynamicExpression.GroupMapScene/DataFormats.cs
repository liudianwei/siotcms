using System;
using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

[Flags]
public enum DataFormats
{
	[Description("自动")]
	Auto = 0,
	[Description("整数")]
	Integer = 1,
	[Description("保留1位小数")]
	Retain1 = 2,
	[Description("保留2位小数")]
	Retain2 = Integer | Retain1,
	[Description("百分比保留1位小数")]
	Percentage1 = 4,
	[Description("百分比保留2位小数")]
	Percentage2 = Integer | Percentage1
}
