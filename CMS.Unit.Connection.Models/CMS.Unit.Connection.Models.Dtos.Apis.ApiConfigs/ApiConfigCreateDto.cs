using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置创建DTO
/// </summary>
public class ApiConfigCreateDto : ApiConfigInputBaseDto
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	[Required]
	public Guid ApiServiceId { get; set; }
}
