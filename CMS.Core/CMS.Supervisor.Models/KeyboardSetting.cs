namespace CMS.Supervisor.Models;

/// <summary>
/// 虚拟键盘设置
/// </summary>
public class KeyboardSetting
{
	/// <summary>
	/// 是否启用虚拟键盘
	/// </summary>
	public bool Enabled { get; set; }

	/// <summary>
	/// Enter键关闭
	/// </summary>
	public bool EnterClose { get; set; }

	/// <summary>
	/// 显示输入范围
	/// </summary>
	public bool DisplayRange { get; set; }

	/// <summary>
	/// 默认键盘模式
	/// number：数字键盘
	/// letter：字母键盘
	/// </summary>
	public string Mode { get; set; } = "number";
}
