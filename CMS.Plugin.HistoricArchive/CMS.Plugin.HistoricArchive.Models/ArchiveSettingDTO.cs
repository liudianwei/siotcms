using CMS.Framework.DataPipline.Models;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Models.Enums;

namespace CMS.Plugin.HistoricArchive.Models;

public class ArchiveSettingDTO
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

	public (bool, string?) Check()
	{
		if (!EnableArchive)
		{
			return (true, null);
		}
		if (ArchiveType == ArchiveType.定时记录)
		{
			if (IntervalValue < 1)
			{
				return (false, "时间间隔只支持正整数");
			}
		}
		else if (ArchiveType == ArchiveType.变化记录)
		{
			if (EnableMinInterval && MinIntervalValue < 1)
			{
				return (false, "时间间隔只支持正整数");
			}
			if (EnableMaxInterval && MaxIntervalValue < 1)
			{
				return (false, "时间间隔只支持正整数");
			}
		}
		return (true, null);
	}

	public static ArchiveSettingDTO? FromEntity(ArchiveSetting? archiveSetting)
	{
		if (archiveSetting != null)
		{
			return new ArchiveSettingDTO
			{
				EnableArchive = archiveSetting.EnableArchive,
				ArchiveType = archiveSetting.ArchiveType,
				IntervalValue = archiveSetting.IntervalValue,
				IntervalUnit = archiveSetting.IntervalUnit,
				EnableDeadZone = archiveSetting.EnableDeadZone,
				DeadZoneType = archiveSetting.DeadZoneType,
				DeadZoneThreshold = archiveSetting.DeadZoneThreshold,
				EnableMinInterval = archiveSetting.EnableMinInterval,
				MinIntervalValue = archiveSetting.MinIntervalValue,
				MinIntervalUnit = archiveSetting.MinIntervalUnit,
				EnableMaxInterval = archiveSetting.EnableMaxInterval,
				MaxIntervalValue = archiveSetting.MaxIntervalValue,
				MaxIntervalUnit = archiveSetting.MaxIntervalUnit
			};
		}
		return null;
	}

	public ArchiveSetting ToEntity()
	{
		return new ArchiveSetting
		{
			EnableArchive = EnableArchive,
			ArchiveType = ArchiveType,
			IntervalValue = IntervalValue,
			IntervalUnit = IntervalUnit,
			EnableDeadZone = EnableDeadZone,
			DeadZoneType = DeadZoneType,
			DeadZoneThreshold = DeadZoneThreshold,
			EnableMinInterval = EnableMinInterval,
			MinIntervalValue = MinIntervalValue,
			MinIntervalUnit = MinIntervalUnit,
			EnableMaxInterval = EnableMaxInterval,
			MaxIntervalValue = MaxIntervalValue,
			MaxIntervalUnit = MaxIntervalUnit
		};
	}
}
