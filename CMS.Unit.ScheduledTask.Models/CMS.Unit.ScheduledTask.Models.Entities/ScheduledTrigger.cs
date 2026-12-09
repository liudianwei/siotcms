using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.ScheduledTask.Models.Enums;

namespace CMS.Unit.ScheduledTask.Models.Entities;

/// <summary>
/// 触发规则
/// </summary>
public class ScheduledTrigger
{
	/// <summary>
	/// 重复频率/间隔时间(值)
	/// </summary>
	public int FrequencyValue { get; set; }

	/// <summary>
	/// 重复频率/间隔时间(单位)，秒 = 1, 分 = 2, 时 = 3, 日 = 4, 月 = 5, 年 = 6, 毫秒 = 7, 周 = 8
	/// </summary>
	public TimeUnit FrequencyUnit { get; set; }

	/// <summary>
	/// 指定时刻勾选框
	/// </summary>
	public bool DesignatedTimeCheck { get; set; }

	/// <summary>
	/// 指定时刻字符串，格式为HH:mm:ss
	/// </summary>
	public string? DesignatedTime { get; set; }

	/// <summary>
	/// 同时满足条件
	/// </summary>
	public bool MatchAll { get; set; }

	/// <summary>
	/// 定时器，同时满足条件的表达式
	/// 变量变化，触发动作的表达式
	/// </summary>
	public string? Condition { get; set; }

	/// <summary>
	/// 触发动作细节，变真 = 1, 变假 = 2, 变化 = 3
	/// </summary>
	public ConditionDetail ConditionDetail { get; set; }

	/// <summary>
	/// 指定时间，定时计划使用, 格式HH:mm:ss
	/// </summary>
	public string? SpecifiedTime { get; set; }

	/// <summary>
	/// 指定日期，定时计划使用
	/// 当间隔时间为周时，取值1-7，分别代表周一到周日
	/// 当间隔时间为月时，取值1-31，分别代表1号到31号
	/// </summary>
	public int[]? SpecifiedDays { get; set; }

	/// <summary>
	/// 最后一天，定时计划使用，当间隔时间为月时有效
	/// </summary>
	public bool LastDayOfMonth { get; set; }

	/// <summary>
	/// 报警点
	/// </summary>
	public IList<Guid>? AlarmPointIds { get; set; }

	/// <summary>
	/// 报警类型
	/// </summary>
	public AlarmTriggerState? AlarmState { get; set; }

	/// <summary>
	/// 报警匹配模式
	/// </summary>
	public MatchMode? AlarmMatchMode { get; set; }

	/// <summary>
	/// 外设事件
	/// </summary>
	public IList<PeripheralForceRequest>? PeripheralForceRequests { get; set; }

	/// <summary>
	/// 外设事件类型
	/// </summary>
	public PeripheralTriggerState? PeripheralState { get; set; }

	/// <summary>
	/// 重复频率勾选框
	/// </summary>
	public bool FrequencyCheck { get; set; }

	/// <summary>
	/// 重复类型
	/// </summary>
	public FrequencyType FrequencyType { get; set; }

	/// <summary>
	/// 重复次数
	/// </summary>
	public int FrequencyTimes { get; set; }

	/// <summary>
	/// 重复直至勾选框
	/// </summary>
	public bool FrequencyEndCheck { get; set; }

	/// <summary>
	/// 重复直至表达式
	/// </summary>
	public string? FrequencyEndCondition { get; set; }

	/// <summary>
	/// 服务启动时初始化
	/// </summary>
	public bool InitOnStart { get; set; }
}
