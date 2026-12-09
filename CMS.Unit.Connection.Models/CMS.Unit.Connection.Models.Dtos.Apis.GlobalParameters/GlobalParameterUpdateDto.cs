using System;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数更新DTO
/// </summary>
public class GlobalParameterUpdateDto : GlobalParameterInputBaseDto, IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }
}
