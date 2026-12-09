using System;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 曲线组-触发时间表，只能单独出来，否则前端修改与后台服务同时修改会导致数据覆盖
/// </summary>
public class CurveGroupTrigger : EntityBase
{
	/// <summary>
	/// 曲线组Id
	/// </summary>
	public int CurveGroupId { get; set; }

	/// <summary>
	/// 实时绘制信号-上一次触发时间
	/// </summary>
	public DateTime? RealTimeRenderSignalLastTriggerTime { get; set; }
}
