using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// API参数DTO
/// </summary>
public class ApiParameterDto : ParameterBaseDto
{
	/// <summary>
	/// 所属API接口ID
	/// </summary>
	[Required]
	public Guid ApiId { get; set; }

	/// <summary>
	/// 上级参数ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 是否请求参数，否则为响应参数
	/// </summary>
	[Required]
	public bool Request { get; set; }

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

	/// <summary>
	/// 是否启用属性
	/// </summary>
	[Required]
	public bool AttributesEnabled { get; set; }

	/// <summary>
	/// 带前缀的参数名
	/// </summary>
	public override string NameWihtPrefix
	{
		get
		{
			if (Request)
			{
				return base.NameWihtPrefix;
			}
			return base.NameWihtPrefix.Replace("Request", "Respond");
		}
	}
}
