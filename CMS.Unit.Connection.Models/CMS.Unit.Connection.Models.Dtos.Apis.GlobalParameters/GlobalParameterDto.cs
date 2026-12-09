using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数DTO
/// </summary>
public class GlobalParameterDto : ParameterBaseDto
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	[Required]
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	[Required]
	public bool Enabled { get; set; }
}
