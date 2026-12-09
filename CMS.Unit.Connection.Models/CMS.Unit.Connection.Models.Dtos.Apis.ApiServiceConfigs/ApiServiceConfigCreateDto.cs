using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;

/// <summary>
/// API服务配置创建DTO
/// </summary>
public class ApiServiceConfigCreateDto : ApiServiceConfigInputBaseDto
{
	/// <summary>
	/// 接口类型
	/// </summary>
	[Required]
	public ApiType ApiType { get; set; }
}
