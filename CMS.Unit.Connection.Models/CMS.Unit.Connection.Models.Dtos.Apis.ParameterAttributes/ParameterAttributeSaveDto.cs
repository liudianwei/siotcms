using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

/// <summary>
/// 参数属性保存DTO
/// </summary>
public class ParameterAttributeSaveDto
{
	/// <summary>
	/// ID
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 表达式
	/// </summary>
	public string? Value { get; set; }
}
