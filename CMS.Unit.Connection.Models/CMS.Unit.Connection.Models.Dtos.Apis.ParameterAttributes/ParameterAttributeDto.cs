using System;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

/// <summary>
/// 参数属性DTO
/// </summary>
public class ParameterAttributeDto
{
	/// <summary>
	/// ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 表达式
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 排序号，越小越靠前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 带前缀的参数名
	/// </summary>
	public virtual string NameWihtPrefix
	{
		get
		{
			if (!string.IsNullOrEmpty(TreePath))
			{
				return "Request_" + TreePath;
			}
			return "Request_" + Name;
		}
	}

	/// <summary>
	/// 树路径（展开树时临时填充）
	/// </summary>
	public string TreePath { get; set; }
}
