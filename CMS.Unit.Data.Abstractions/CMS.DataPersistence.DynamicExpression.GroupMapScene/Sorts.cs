using System;
using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

[Flags]
public enum Sorts
{
	[Description("默认")]
	Default = 0,
	[Description("正序")]
	Ascending = 1,
	[Description("倒序")]
	Descending = 2
}
