using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// 用于调试的API参数DTO
/// </summary>
public class ApiParameterDebugDto : ApiParameterImportDto
{
	/// <summary>
	/// 子参数
	/// </summary>
	public new IEnumerable<ApiParameterDebugDto>? Children { get; set; }

	/// <summary>
	/// 是否系统内置属性
	/// </summary>
	[Required]
	public bool Systematic { get; set; }

	/// <summary>
	/// 是否禁用
	/// </summary>
	[Required]
	public bool Disabled { get; set; }
}
