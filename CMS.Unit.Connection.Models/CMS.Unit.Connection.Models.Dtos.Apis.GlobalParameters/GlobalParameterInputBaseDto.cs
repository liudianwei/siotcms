using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数输入DTO基类
/// </summary>
public class GlobalParameterInputBaseDto
{
	/// <summary>
	/// 参数名
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 数据类型
	/// <see cref="P:CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters.GlobalParameterInputBaseDto.DataType" />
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
	/// 是否启用
	/// </summary>
	[Required]
	public bool Enabled { get; set; }

	/// <summary>
	/// 是否必填
	/// </summary>
	[Required]
	public bool Required { get; set; }
}
