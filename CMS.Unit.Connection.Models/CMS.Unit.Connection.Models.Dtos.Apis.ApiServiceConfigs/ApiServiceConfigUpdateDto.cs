using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;

/// <summary>
/// API服务配置更新DTO
/// </summary>
public class ApiServiceConfigUpdateDto : ApiServiceConfigInputBaseDto, IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[Required]
	public Guid Id { get; set; }
}
