using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

/// <summary>
/// 数据调试请求对象
/// </summary>
public class DataDebugInput : DataDebugExportInput
{
	/// <summary>
	/// Skip count (beginning of the page).
	/// </summary>
	[Required]
	[DefaultValue(1)]
	public int PageIndex { get; set; }

	/// <summary>
	/// Maximum result count should be returned. This is generally used to limit result count on paging.
	/// </summary>
	[Required]
	[DefaultValue(50)]
	public int PageSize { get; set; }
}
