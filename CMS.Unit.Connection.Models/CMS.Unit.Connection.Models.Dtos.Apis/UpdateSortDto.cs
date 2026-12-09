using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis;

/// <summary>
/// 更新对象排序DTO
/// </summary>
public class UpdateSortDto
{
	/// <summary>
	/// 被移动对象的ID
	/// </summary>
	[Required]
	public Guid Id { get; set; }

	/// <summary>
	/// 参考对象的ID
	/// </summary>
	[Required]
	public Guid ReferenceId { get; set; }

	/// <summary>
	/// 是否将被移动对象放在参考对象的上方，否则放在下方
	/// </summary>
	public bool Upper { get; set; }
}
