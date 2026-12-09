using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 曲线
/// </summary>
public class Curve : EntityBase
{
	/// <summary>
	/// 曲线组Id
	/// </summary>
	public int CurveGroupId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	[Required]
	[StringLength(255)]
	public string Name { get; set; }

	/// <summary>
	/// 颜色
	/// </summary>
	[Required]
	[StringLength(10)]
	public string Color { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	[Required]
	[StringLength(255)]
	public string TagName { get; set; }

	/// <summary>
	/// 分区
	/// </summary>
	public ushort Partition { get; set; } = 1;

	/// <summary>
	/// Y轴
	/// </summary>
	public ushort YAxis { get; set; } = 1;

	/// <summary>
	/// Y轴最大值
	/// </summary>
	public double? YAxisMax { get; set; }

	/// <summary>
	/// Y轴最小值
	/// </summary>
	public double? YAxisMin { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int SortOrder { get; set; } = 1;
}
