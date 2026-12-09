using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数创建DTO
/// </summary>
public class GlobalParameterCreateDto : GlobalParameterInputBaseDto
{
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
