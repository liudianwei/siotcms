using System;
using System.Collections.Generic;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置查询DTO
/// </summary>
public class ApiConfigQueryDto
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	public Guid? ApiServiceId { get; set; }

	/// <summary>
	/// 模糊查询关键字
	/// </summary>
	public string? Keyword { get; set; }

	/// <summary>
	/// 请求方法
	/// </summary>
	public ICollection<HttpMethod>? Methods { get; set; }
}
