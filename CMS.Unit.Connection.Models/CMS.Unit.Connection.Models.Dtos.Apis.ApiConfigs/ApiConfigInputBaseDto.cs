using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置输入DTO基类
/// </summary>
public class ApiConfigInputBaseDto
{
	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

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
	/// </summary>
	public string? RequestContentType { get; set; }

	/// <summary>
	/// 请求Body示例
	/// </summary>
	public string? RequestBodyExample { get; set; }

	/// <summary>
	/// 响应ContentType
	/// </summary>
	public string? ResponseContentType { get; set; }

	/// <summary>
	/// 响应Body示例
	/// </summary>
	public string? ResponseBodyExample { get; set; }
}
