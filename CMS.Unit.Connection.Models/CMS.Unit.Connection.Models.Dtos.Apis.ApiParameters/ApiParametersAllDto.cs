using System.Collections.Generic;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// 一个API接口的所有参数DTO
/// 不包含全局参数
/// </summary>
public class ApiParametersAllDto
{
	/// <summary>
	/// 请求Header参数
	/// </summary>
	public IEnumerable<ApiParameterDto> RequestHeaders { get; set; } = new List<ApiParameterDto>();

	/// <summary>
	/// URL路径参数
	/// </summary>
	public IEnumerable<ApiParameterDto> PathVariables { get; set; } = new List<ApiParameterDto>();

	/// <summary>
	/// URL查询参数
	/// </summary>
	public IEnumerable<ApiParameterDto> QueryParameters { get; set; } = new List<ApiParameterDto>();

	/// <summary>
	/// 请求Body参数树
	/// </summary>
	public IEnumerable<ApiParameterTreeNodeDto> RequestBodyTree { get; set; } = new List<ApiParameterTreeNodeDto>();

	/// <summary>
	/// 响应Body参数树
	/// </summary>
	public IEnumerable<ApiParameterTreeNodeDto> ResponseBodyTree { get; set; } = new List<ApiParameterTreeNodeDto>();

	/// <summary>
	/// 全局参数列表，包含当前API的调整
	/// </summary>
	public IEnumerable<GlobalParameterDto> GlobalParameters { get; set; } = new List<GlobalParameterDto>();
}
