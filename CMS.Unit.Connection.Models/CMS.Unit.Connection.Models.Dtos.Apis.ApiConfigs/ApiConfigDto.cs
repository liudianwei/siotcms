using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置DTO
/// </summary>
public class ApiConfigDto : IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[Required]
	public Guid Id { get; set; }

	/// <summary>
	/// 所属API服务ID
	/// </summary>
	[Required]
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 请求方法
	/// </summary>
	[Required]
	public HttpMethod Method { get; set; }

	/// <summary>
	/// 请求地址，相对地址
	/// </summary>
	public string? Url { get; set; }

	/// <summary>
	/// 请求ContentType
	/// Get/Delete/Head/Options等请求方式不需要设置
	/// </summary>
	public string? RequestContentType { get; set; }

	/// <summary>
	/// 请求Body示例
	/// </summary>
	public string? RequestBodyExample { get; set; }

	/// <summary>
	/// 响应ContentType
	/// Delete/Head/Options等请求方式不需要设置
	/// </summary>
	public string? ResponseContentType { get; set; }

	/// <summary>
	/// 响应Body示例
	/// </summary>
	public string? ResponseBodyExample { get; set; }

	/// <summary>
	/// 排序，小的在前
	/// </summary>
	[Required]
	public int Sort { get; set; }

	/// <summary>
	/// 是否模拟状态
	/// </summary>
	[Required]
	public bool Mocked { get; set; }

	/// <summary>
	/// 是否有效的API接口配置
	/// </summary>
	public bool Valid
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Url))
			{
				return false;
			}
			if (Method != HttpMethod.Get && Method != HttpMethod.Delete && string.IsNullOrWhiteSpace(RequestContentType))
			{
				return false;
			}
			if (Method != HttpMethod.Delete && string.IsNullOrWhiteSpace(ResponseContentType))
			{
				return false;
			}
			return true;
		}
	}
}
