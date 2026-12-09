using System;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// API参数更新DTO
/// </summary>
public class ApiParameterUpdateDto : ApiParameterInputBaseDto, IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }
}
