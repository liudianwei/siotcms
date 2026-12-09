namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口配置导入导出DTO
/// </summary>
public class ApiConfigImportDto
{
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
	public string? Method { get; set; }

	/// <summary>
	/// 请求地址，相对地址
	/// </summary>
	public string? Url { get; set; }

	/// <summary>
	/// URL查询参数的JSON字符串
	/// </summary>
	public string? QueryParameters { get; set; }

	/// <summary>
	/// URL路径参数的JSON字符串
	/// </summary>
	public string? PathVariables { get; set; }

	/// <summary>
	/// 请求头的JSON字符串
	/// </summary>
	public string? RequestHeaders { get; set; }

	/// <summary>
	/// 请求Body的ContentType
	/// </summary>
	public string? RequestContentType { get; set; }

	/// <summary>
	/// 请求Body参数的JSON字符串
	/// </summary>
	public string? RequestBody { get; set; }

	/// <summary>
	/// 响应Body的ContentType
	/// </summary>
	public string? ResponseContentType { get; set; }

	/// <summary>
	/// 响应Body参数的JSON字符串
	/// </summary>
	public string? ResponseBody { get; set; }
}
