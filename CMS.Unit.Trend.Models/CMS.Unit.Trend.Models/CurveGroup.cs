using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 曲线组
/// </summary>
public class CurveGroup : EntityBase
{
	/// <summary>
	/// 名称
	/// </summary>
	[Required]
	[StringLength(255)]
	public string Name { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int SortOrder { get; set; } = 1;

	/// <summary>
	/// 实时设置是否生效
	/// </summary>
	public bool RealTimeConfigEnabled { get; set; }

	/// <summary>
	/// 实时绘制频率-值
	/// </summary>
	[Required]
	public int RealTimeRenderFreq { get; set; }

	/// <summary>
	/// 实时绘制频率-单位
	/// </summary>
	[Required]
	[StringLength(50)]
	public string RealTimeRenderFreqUnit { get; set; }

	/// <summary>
	/// 启用实时绘制信号/清除信号
	/// </summary>
	public bool RealTimeSignalEnabled { get; set; }

	/// <summary>
	/// 实时绘制信号
	/// </summary>
	[StringLength(255)]
	public string? RealTimeRenderSignal { get; set; }

	/// <summary>
	/// 实时绘制信号-判断规则
	/// </summary>
	[Required]
	public ESignalRule? RealTimeRenderSignalRule { get; set; }

	/// <summary>
	/// 实时清除信号
	/// </summary>
	[StringLength(255)]
	public string? RealTimeClearSignal { get; set; }

	/// <summary>
	/// 实时清除信号-判断规则
	/// </summary>
	[Required]
	public ESignalRule? RealTimeClearSignalRule { get; set; }
}
