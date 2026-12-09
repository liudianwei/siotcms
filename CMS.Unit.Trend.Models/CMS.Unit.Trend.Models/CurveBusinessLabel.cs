using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 曲线业务标签
/// </summary>
public class CurveBusinessLabel : EntityBase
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
	/// 变量名
	/// </summary>
	[Required]
	[StringLength(255)]
	public string TagName { get; set; }

	/// <summary>
	/// 业务标签类型
	/// </summary>
	[Required]
	public EBusinessLabelType? Type { get; set; }

	/// <summary>
	/// 是否实时曲线绘制
	/// </summary>
	public bool IsRealTime { get; set; }

	/// <summary>
	/// 是否历史曲线查询
	/// </summary>
	public bool IsHistory { get; set; }

	/// <summary>
	/// 是否附件曲线标注
	/// </summary>
	public bool IsAttachAnnotation { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int SortOrder { get; set; } = 1;
}
