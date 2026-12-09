namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 批量添加变量
/// </summary>
public class VarBatchAddIODto : VarBatchAddDto
{
	/// <summary>
	/// 协议名称
	/// </summary>
	public string ProtocalName { get; set; }

	/// <summary>
	/// 型号名
	/// </summary>
	public string Model { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	public string DataType { get; set; }

	/// <summary>
	/// 字符串长度
	/// </summary>
	public string? StrLength { get; set; }
}
