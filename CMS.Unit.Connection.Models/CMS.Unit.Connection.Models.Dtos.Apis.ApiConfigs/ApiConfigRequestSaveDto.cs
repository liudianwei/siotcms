using System.Collections.Generic;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;

/// <summary>
/// 保存API接口配置请求DTO
/// </summary>
public class ApiConfigRequestSaveDto : ApiConfigUpdateDto
{
	/// <summary>
	/// 请求Header参数
	/// </summary>
	public IEnumerable<ApiParameterImportDto> RequestHeaders { get; set; } = new List<ApiParameterImportDto>();

	/// <summary>
	/// URL路径参数
	/// </summary>
	public IEnumerable<ApiParameterImportDto> PathVariables { get; set; } = new List<ApiParameterImportDto>();

	/// <summary>
	/// URL查询参数
	/// </summary>
	public IEnumerable<ApiParameterImportDto> QueryParameters { get; set; } = new List<ApiParameterImportDto>();

	/// <summary>
	/// 请求Body参数树
	/// </summary>
	public IEnumerable<ApiParameterImportDto> RequestBodyTree { get; set; } = new List<ApiParameterImportDto>();

	/// <summary>
	/// 全局参数
	/// </summary>
	public IEnumerable<GlobalParameterFullSaveDto> GlobalParameters { get; set; } = new List<GlobalParameterFullSaveDto>();
}
