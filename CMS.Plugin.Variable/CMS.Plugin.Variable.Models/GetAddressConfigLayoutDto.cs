using System.Collections.Generic;
using CMS.Framework.Variable.Protocol;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 获取地址的布局
/// </summary>
public class GetAddressConfigLayoutDto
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
	/// 完整地址格式化字符串
	/// </summary>
	public string Address { get; set; }

	/// <summary>
	/// 字符串长度
	/// </summary>
	public string? StrLength { get; set; }

	/// <summary>
	/// 当前的用户选项
	/// </summary>
	public IEnumerable<UIElementFilter>? Filters { get; set; }

	/// <summary>
	/// 上一个布局配置
	/// </summary>
	public DesignerUIElements? PreviousLayout { get; set; }
}
