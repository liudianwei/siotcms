using System.Collections.Generic;

namespace CMS.Unit.Connection.Models.Dtos.DBConnections;

/// <summary>
/// 字段配置
/// </summary>
public class FieldConfigInfoDto
{
	/// <summary>
	/// 项目id
	/// </summary>
	public long ItemId { get; set; }

	/// <summary>
	/// 字段配置
	/// </summary>
	public List<FieldConfigDto> FieldConfigs { get; set; } = new List<FieldConfigDto>();
}
