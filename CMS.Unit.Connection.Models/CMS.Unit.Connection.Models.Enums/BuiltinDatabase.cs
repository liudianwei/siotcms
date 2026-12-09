using System.ComponentModel;

namespace CMS.Unit.Connection.Models.Enums;

/// <summary>
/// 内置数据库实例枚举
/// </summary>
public enum BuiltinDatabase
{
	/// <summary>
	/// data库
	/// </summary>
	[Description("默认工程data库")]
	Data,
	/// <summary>
	/// runtime库
	/// </summary>
	[Description("默认工程runtime库")]
	Runtime,
	/// <summary>
	/// project库
	/// </summary>
	[Description("默认工程project库")]
	Project
}
