using CMS.Framework.DataPipline.Models;
using CMS.Unit.HistoricArchive.Models.Enums;

namespace CMS.Unit.HistoricArchive.Models;

/// <summary>
/// 归档配置
/// </summary>
public class ArchiveSetting
{
	/// <summary>
	/// 是否启用历史归档
	/// </summary>
	public bool EnableArchive { get; set; }

	/// <summary>
	/// 记录类型: 定时记录 = 0, 变化记录 = 1
	/// </summary>
	public ArchiveType ArchiveType { get; set; }

	/// <summary>
	/// 时间间隔(值)
	/// </summary>
	public int IntervalValue { get; set; }

	/// <summary>
	/// 时间间隔(单位): Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6
	/// </summary>
	public TimeUnit IntervalUnit { get; set; }

	/// <summary>
	/// 变量为空不记录
	/// </summary>
	public bool NotArchiveNull { get; set; }

	/// <summary>
	/// 启用死区
	/// </summary>
	public bool EnableDeadZone { get; set; }

	/// <summary>
	/// 死区类型: 绝对值 = 0, 百分比 = 1
	/// </summary>
	public DeadZoneType DeadZoneType { get; set; }

	/// <summary>
	/// 死区阈值
	/// </summary>
	public double DeadZoneThreshold { get; set; }

	/// <summary>
	/// 是否启用最小时间间隔
	/// </summary>
	public bool EnableMinInterval { get; set; }

	/// <summary>
	/// 最小时间间隔(值)
	/// </summary>
	public int MinIntervalValue { get; set; }

	/// <summary>
	/// 最小时间间隔(单位): Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6
	/// </summary>
	public TimeUnit MinIntervalUnit { get; set; }

	/// <summary>
	/// 是否启用最大时间间隔自动补偿
	/// </summary>
	public bool EnableMaxInterval { get; set; }

	/// <summary>
	/// 最大时间间隔(值)
	/// </summary>
	public int MaxIntervalValue { get; set; }

	/// <summary>
	/// 最大时间间隔(单位): Unknow = 0, 秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6
	/// </summary>
	public TimeUnit MaxIntervalUnit { get; set; }
}
