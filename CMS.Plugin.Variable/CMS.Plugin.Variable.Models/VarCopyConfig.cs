namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 变量复制配置
/// </summary>
public class VarCopyConfig
{
	/// <summary>
	/// 复制源Id
	/// </summary>
	public int CopyFromId { get; set; }

	/// <summary>
	/// 复制规则
	/// </summary>
	public VarCopyRule Rule { get; set; }

	/// <summary>
	/// 旧值
	/// </summary>
	public string? OldValue { get; set; }

	/// <summary>
	/// 新值
	/// </summary>
	public string NewValue { get; set; } = string.Empty;
}
