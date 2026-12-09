using System.ComponentModel;

namespace CMS.Unit.HistoricArchive.Models.Enums;

/// <summary>
/// 记录类型
/// </summary>
public enum ArchiveType
{
	/// <summary>
	/// 定时记录
	/// </summary>
	[Description("定时记录")]
	定时记录,
	/// <summary>
	/// 变化记录
	/// </summary>
	变化记录
}
