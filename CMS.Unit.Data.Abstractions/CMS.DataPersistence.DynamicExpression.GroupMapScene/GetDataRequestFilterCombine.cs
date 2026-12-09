using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public enum GetDataRequestFilterCombine
{
	[Description("空")]
	None,
	[Description("与")]
	And,
	[Description("或")]
	Or,
	[Description("非")]
	Not
}
