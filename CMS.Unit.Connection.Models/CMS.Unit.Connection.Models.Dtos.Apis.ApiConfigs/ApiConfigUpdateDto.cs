using System;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置更新DTO
/// </summary>
public class ApiConfigUpdateDto : ApiConfigInputBaseDto, IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }
}
