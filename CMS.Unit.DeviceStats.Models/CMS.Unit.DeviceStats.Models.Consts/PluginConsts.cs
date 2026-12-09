namespace CMS.Unit.DeviceStats.Models.Consts;

/// <summary>
/// 插件常量
/// </summary>
public static class PluginConsts
{
	/// <summary>
	/// 插件名称
	/// </summary>
	public const string PluginName = "设备运行统计";

	/// <summary>
	/// 插件ID
	/// </summary>
	public const string PluginKey = "Pedestal_DeviceStats";

	/// <summary>
	/// 数据管道类型
	/// </summary>
	public const string PipelineType = "DeviceStats";

	/// <summary>
	/// 每分钟执行一次的数据池ID
	/// </summary>
	public const string DataPoolByMinute = "ByMinute";

	/// <summary>
	/// 根据班次变更触发的数据池ID
	/// </summary>
	public const string DataPoolByShift = "ByShift";

	/// <summary>
	/// 数据清零触发的数据池ID
	/// </summary>
	public const string DataPoolByClear = "ByClear";

	/// <summary>
	/// 实时统计范围变更触发的数据池ID
	/// </summary>
	public const string DataPoolByRange = "ByRange";

	/// <summary>
	/// 设备状态为整形变量时，状态变量字典的键
	/// </summary>
	public const string StateDefaultKey = "key";

	/// <summary>
	/// 运行状态的系统名称
	/// </summary>
	public const string RunningStateSystemName = "运行";

	/// <summary>
	/// 停机状态的系统名称
	/// </summary>
	public const string ShutdownStateSystemName = "停机";

	/// <summary>
	/// 班次变量名称
	/// </summary>
	public const string ShiftVariableName = "System_Shift";

	/// <summary>
	/// 班次日期变量名称
	/// </summary>
	public const string ShiftDateVariableName = "System_ShiftDate";

	/// <summary>
	/// 实时统计范围为班次
	/// </summary>
	public const string StatsRangeShift = "0";

	/// <summary>
	/// 实时统计范围为班次日
	/// </summary>
	public const string StatsRangeShiftDate = "1";

	/// <summary>
	/// 未识别的状态类型
	/// </summary>
	public const string DefaultStateType = "未标识";

	/// <summary>
	/// 是
	/// </summary>
	public const string Yes = "是";

	/// <summary>
	/// 否
	/// </summary>
	public const string No = "否";

	/// <summary>
	/// 多语言中的附件id
	/// </summary>
	public const string MultipleLanguageAttachmentId = "7b723b70-64c3-3c63-e172-67e43751943a";
}
