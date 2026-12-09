namespace CMS.Unit.ScheduledTask.Models.Enums;

/// <summary>
/// 触发类型，Unknown = 0, 定时器 = 1, 定时计划 = 2, 变量变化 = 3, 报警事件 = 4, 外设事件 = 5, 服务启动 = 6, 服务退出 = 7
/// </summary>
public enum TriggerType
{
	/// <summary>
	/// 未知类型
	/// </summary>
	Unknown,
	/// <summary>
	/// 定时器
	/// </summary>
	定时器,
	/// <summary>
	/// 定时计划
	/// </summary>
	定时计划,
	/// <summary>
	/// 变量变化
	/// </summary>
	变量变化,
	/// <summary>
	/// 报警事件
	/// </summary>
	报警事件,
	/// <summary>
	/// 外设事件
	/// </summary>
	外设事件,
	/// <summary>
	/// 服务启动
	/// </summary>
	服务启动,
	/// <summary>
	/// 服务退出
	/// </summary>
	服务退出
}
