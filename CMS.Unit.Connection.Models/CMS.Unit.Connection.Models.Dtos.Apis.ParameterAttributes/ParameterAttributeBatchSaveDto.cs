using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;

/// <summary>
/// 参数属性全量保存DTO
/// </summary>
public class ParameterAttributeBatchSaveDto
{
	/// <summary>
	/// 所属参数ID
	/// </summary>
	[Required]
	public Guid ParameterId { get; set; }

	/// <summary>
	/// 属性列表
	/// </summary>
	public IEnumerable<ParameterAttributeSaveDto> Attributes { get; set; }
}
