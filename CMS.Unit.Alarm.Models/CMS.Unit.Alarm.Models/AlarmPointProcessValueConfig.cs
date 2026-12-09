using CMS.Unit.Alarm.Models.Enums;

namespace CMS.Unit.Alarm.Models;

/// <summary>
/// 报警点过程值配置
/// </summary>
public class AlarmPointProcessValueConfig
{
	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 类型
	/// </summary>
	public FieldType DataType { get; set; } = FieldType.文本;

	/// <summary>
	/// 过程值表达式
	/// </summary>
	public string Expression { get; set; }
}
