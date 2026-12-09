namespace CMS.Unit.Alarm.Models;

/// <summary>
/// 报警触发状态，0 = 未激活（恢复），1 = 激活（触发）
/// </summary>
public enum AlarmTriggerState
{
	Inactive,
	Active
}
