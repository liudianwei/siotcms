using System.ComponentModel;

namespace CMS.Unit.Connection.Models.Enums.DiagramQueries;

/// <summary>
/// 返回的数据格式
/// </summary>
public enum DataFormat
{
	/// <summary>
	/// 自动
	/// </summary>
	[Description("自动")]
	Auto,
	/// <summary>
	/// 整数
	/// </summary>
	[Description("整数")]
	Integer,
	/// <summary>
	/// 保留1位小数
	/// </summary>
	[Description("保留1位小数")]
	Retain1,
	/// <summary>
	/// 保留2位小数
	/// </summary>
	[Description("保留2位小数")]
	Retain2,
	/// <summary>
	/// 百分比保留1位小数
	/// </summary>
	[Description("百分比保留1位小数")]
	Percentage1,
	/// <summary>
	/// 百分比保留2位小数
	/// </summary>
	[Description("百分比保留2位小数")]
	Percentage2
}
