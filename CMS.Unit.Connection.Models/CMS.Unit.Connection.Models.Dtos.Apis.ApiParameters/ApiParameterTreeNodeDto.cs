using System.Collections.Generic;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;

/// <summary>
/// API参数树节点DTO
/// </summary>
public class ApiParameterTreeNodeDto : ApiParameterDto
{
	/// <summary>
	/// 子节点列表
	/// </summary>
	public IEnumerable<ApiParameterTreeNodeDto> Children { get; set; } = new List<ApiParameterTreeNodeDto>();

	/// <summary>
	/// 属性列表，目前仅Request Body参数支持属性
	/// </summary>
	public IEnumerable<ParameterAttributeDto> Attributes { get; set; } = new List<ParameterAttributeDto>();
}
