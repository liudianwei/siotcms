using System.ComponentModel.DataAnnotations;
using CMS.RuntimeDb.Models.Entities.Base;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 设备日志
/// </summary>
public sealed class DeviceLog : LogBase
{
	/// <summary>
	/// 变量来源，外部变量、内部变量、共享变量
	/// </summary>
	public string Source { get; set; } = string.Empty;

	/// <summary>
	/// 操作设备
	/// </summary>
	[StringLength(255)]
	public string Device { get; set; }

	/// <summary>
	/// 变量组
	/// </summary>
	[StringLength(255)]
	public string Group { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	[StringLength(255)]
	public string TagName { get; set; }

	/// <summary>
	/// 变量描述
	/// </summary>
	[StringLength(255)]
	public string TagDescription { get; set; }

	/// <summary>
	/// 变量数据类型
	/// </summary>
	public int? TagDataType { get; set; }

	/// <summary>
	/// 变量前一值
	/// </summary>
	[StringLength(255)]
	public string? PreTagValue { get; set; }

	/// <summary>
	/// 变量当前值
	/// </summary>
	[StringLength(255)]
	public string? CurrentTagValue { get; set; }

	/// <summary>
	/// 操作页面
	/// </summary>
	[StringLength(255)]
	public string? Page { get; set; }

	/// <summary>
	/// 操作组件
	/// </summary>
	[StringLength(255)]
	public string? Component { get; set; }

	/// <summary>
	/// 触发的事件
	/// </summary>
	public string? Event { get; set; }

	/// <summary>
	/// 可变参数，例如变量名
	/// </summary>
	[StringLength(65535)]
	public string DynamicParams { get; set; }
}
