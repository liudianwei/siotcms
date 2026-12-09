using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis;

/// <summary>
/// 参数DTO基类
/// </summary>
public class ParameterBaseDto : IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[Required]
	public Guid Id { get; set; }

	/// <summary>
	/// 参数位置
	/// </summary>
	[Required]
	public ParameterPosition Position { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 数据类型 string/int/bool
	/// <see cref="P:CMS.Unit.Connection.Models.Dtos.Apis.ParameterBaseDto.DataType" />
	/// </summary>
	[Required]
	public string DataType { get; set; }

	/// <summary>
	/// 当为请求参数时，表示值表达式；
	/// 当为响应参数时，表示写入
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
	/// 排序，小的在前
	/// </summary>
	[Required]
	public int Sort { get; set; }

	/// <summary>
	/// 是否必填
	/// </summary>
	[Required]
	public bool Required { get; set; }

	/// <summary>
	/// 带前缀的参数名
	/// </summary>
	public virtual string NameWihtPrefix
	{
		get
		{
			if (string.IsNullOrEmpty(TreePath))
			{
				return $"Request_{Position}_{Name}";
			}
			return $"Request_{Position}_{TreePath}";
		}
	}

	/// <summary>
	/// 树路径（展开树时临时填充）
	/// </summary>
	public string TreePath { get; set; }
}
