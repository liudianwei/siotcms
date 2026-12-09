using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;

/// <summary>
/// 全局参数批量保存DTO
/// </summary>
public class GlobalParameterBatchSaveDto
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	[Required]
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 更新的参数列表
	/// </summary>
	public IEnumerable<GlobalParameterFullSaveDto> Parameters { get; set; }
}
