using CMS.Framework.Variable;

namespace CMS.Plugin.LogManagement.Services.Abstractions;

/// <summary>
/// 查询设备项
/// </summary>
public class DeviceItem
{
	/// <summary>
	/// 键
	/// </summary>
	public string Key { get; set; }

	/// <summary>
	/// 显示值
	/// </summary>
	public string Value { get; set; }

	/// <summary>
	/// 类型
	/// </summary>
	public VariableType Type { get; set; }
}
