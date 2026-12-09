namespace CMS.Plugin.Variable.Models.AutoTag;

public class AutoTagAddInfo
{
	/// <summary>
	/// 变量名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 变量数据类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 变量地址
	/// </summary>
	public string Address { get; set; } = string.Empty;

	/// <summary>
	/// 字符长度
	/// </summary>
	public int? StringLength { get; set; }
}
