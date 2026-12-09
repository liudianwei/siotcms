using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// 用于批量导入的API参数DTO
/// </summary>
public class ApiParameterImportDto
{
	/// <summary>
	/// 是否必填
	/// </summary>
	[Required]
	public bool Required { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 数据类型
	/// <see cref="P:CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters.ApiParameterImportDto.DataType" />
	/// </summary>
	[Required]
	public string DataType { get; set; }

	/// <summary>
	/// 当为请求参数时，表示值表达式；
	/// 当为响应参数时，表示写入
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 是否启用属性
	/// </summary>
	[Required]
	public bool AttributesEnabled { get; set; }

	/// <summary>
	/// 说明
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 子参数
	/// </summary>
	public IEnumerable<ApiParameterImportDto>? Children { get; set; }

	/// <summary>
	/// 属性列表，目前仅Request Body参数支持属性
	/// </summary>
	public IEnumerable<ParameterAttributeImportDto>? Attributes { get; set; }
}
