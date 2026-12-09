using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Unit.Trend.Models;

/// <summary>
/// 曲线分析配置
/// </summary>
public class CurveAnalysis : EntityBase
{
	/// <summary>
	/// 曲线ID
	/// </summary>
	public int CurveId { get; set; }

	/// <summary>
	/// 分析名
	/// </summary>
	[Required]
	[StringLength(255)]
	public string Name { get; set; }

	/// <summary>
	/// 配置
	/// </summary>
	[Column(TypeName = "text")]
	public string Configuration { get; set; }

	/// <summary>
	/// 排序号
	/// </summary>
	public int SortOrder { get; set; } = 1;
}
