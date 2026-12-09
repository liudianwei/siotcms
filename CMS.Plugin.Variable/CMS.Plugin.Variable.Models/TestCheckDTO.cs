using CMS.Framework.Variable;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 变量校验DTO
/// </summary>
public class TestCheckDTO
{
	/// <summary>
	/// 类型
	/// </summary>
	public VariableDataType Type { get; set; }

	/// <summary>
	/// 缩放比
	/// </summary>
	public double? Zoom { get; set; }

	/// <summary>
	/// 值
	/// </summary>
	public string Value { get; set; }
}
