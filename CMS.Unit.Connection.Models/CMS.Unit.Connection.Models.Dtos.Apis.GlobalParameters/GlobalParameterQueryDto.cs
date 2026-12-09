using System;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数查询DTO
/// </summary>
public class GlobalParameterQueryDto
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	public Guid? ApiServiceId { get; set; }

	/// <summary>
	/// 参数位置
	/// </summary>
	public ParameterPosition? Position { get; set; }
}
