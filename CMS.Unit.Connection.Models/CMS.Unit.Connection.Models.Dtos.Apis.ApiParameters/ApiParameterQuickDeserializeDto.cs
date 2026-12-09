using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// JSON格式的参数快速解析，只用于Body参数
/// </summary>
public class ApiParameterQuickDeserializeDto : ApiParameterQuickImportDto
{
	/// <summary>
	/// Body参数树
	/// </summary>
	public IEnumerable<ApiParameterImportDto> BodyTree { get; set; } = new List<ApiParameterImportDto>();
}
