using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// API参数输入DTO基类
/// </summary>
public class ApiParameterInputBaseDto
{
	/// <summary>
	/// 参数名
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 数据类型
	/// <see cref="P:CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters.ApiParameterInputBaseDto.DataType" />
	/// </summary>
	[Required]
	public string DataType { get; set; }

	/// <summary>
	/// 值表达式
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 示例值
	/// </summary>
	public string? ValueExample { get; set; }

	/// <summary>
	/// 说明
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 是否必填
	/// </summary>
	[Required]
	public bool Required { get; set; }

	/// <summary>
	/// 是否启用属性
	/// </summary>
	[Required]
	public bool AttributesEnabled { get; set; }
}
