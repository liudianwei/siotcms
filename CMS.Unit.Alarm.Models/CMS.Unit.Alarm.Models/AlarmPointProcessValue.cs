using System;

namespace CMS.Unit.Alarm.Models;

/// <summary>
/// 报警点过程值配置
/// </summary>
public class AlarmPointProcessValue
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警点ID
	/// </summary>
	public Guid AlarmPointId { get; set; }

	/// <summary>
	/// 过程值配置ID
	/// </summary>
	public Guid ConfigId { get; set; }

	/// <summary>
	/// 过程值表达式
	/// </summary>
	public string Expression { get; set; }
}
