using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// API参数创建DTO
/// </summary>
public class ApiParameterCreateDto : ApiParameterInputBaseDto
{
	/// <summary>
	/// 所属API接口ID
	/// </summary>
	[Required]
	public Guid ApiId { get; set; }

	/// <summary>
	/// 参数位置
	/// 仅支持Header、Query、Body
	/// </summary>
	[Required]
	public ParameterPosition Position { get; set; }

	/// <summary>
	/// 上级参数ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 是否请求参数，否则为响应参数
	/// </summary>
	[Required]
	public bool Request { get; set; }
}
