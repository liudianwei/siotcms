using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全量更新时使用的DTO
/// </summary>
public class GlobalParameterFullSaveDto : GlobalParameterInputBaseDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 所属API服务ID
	/// </summary>
	[Required]
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 参数位置
	/// 仅支持Header、Query、Body
	/// </summary>
	[Required]
	public ParameterPosition Position { get; set; }
}
