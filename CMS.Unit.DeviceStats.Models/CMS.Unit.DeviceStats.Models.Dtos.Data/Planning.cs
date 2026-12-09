namespace CMS.Unit.DeviceStats.Models.Dtos.Data;

/// <summary>
/// 计划
/// </summary>
public class Planning
{
	/// <summary>
	/// 计划产量
	/// </summary>
	public decimal PlanOutput { get; set; }

	/// <summary>
	/// 理论节拍时间(s)
	/// </summary>
	public decimal CycleTime { get; set; }

	/// <summary>
	/// 班次或班次日的计划
	/// </summary>
	public ShiftOrDatePlan ShiftPlan { get; set; }
}
