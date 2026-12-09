using System.Collections.Generic;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// API接口调试DTO
/// </summary>
public class ApiDebugDto : ApiConfigUpdateDto
{
	/// <summary>
	/// 请求Header参数
	/// </summary>
	public IEnumerable<ApiParameterDebugDto> RequestHeaders { get; set; } = new List<ApiParameterDebugDto>();

	/// <summary>
	/// URL路径参数
	/// </summary>
	public IEnumerable<ApiParameterDebugDto> PathVariables { get; set; } = new List<ApiParameterDebugDto>();

	/// <summary>
	/// URL查询参数
	/// </summary>
	public IEnumerable<ApiParameterDebugDto> QueryParameters { get; set; } = new List<ApiParameterDebugDto>();

	/// <summary>
	/// 请求Body参数树
	/// </summary>
	public IEnumerable<ApiParameterDebugDto> RequestBodyTree { get; set; } = new List<ApiParameterDebugDto>();

	/// <summary>
	/// 全局参数
	/// </summary>
	public IEnumerable<GlobalParameterFullSaveDto> GlobalParameters { get; set; } = new List<GlobalParameterFullSaveDto>();
}
