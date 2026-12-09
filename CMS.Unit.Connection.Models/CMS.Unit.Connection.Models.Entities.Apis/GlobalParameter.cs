using System;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 全局参数配置
/// 全局参数只支持number, string, boolean
/// </summary>
public class GlobalParameter : ParameterBase
{
	/// <summary>
	/// 所属API服务ID
	/// </summary>
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; } = true;
}
