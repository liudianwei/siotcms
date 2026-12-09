using System.Collections.Generic;
using CMS.Framework.Variable.Protocol;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 校验地址的布局
/// </summary>
public class ValidateAddressConfigDto
{
	/// <summary>
	/// 数据类型
	/// </summary>
	public string DataType { get; set; }

	/// <summary>
	/// 当前的用户选项
	/// </summary>
	public IEnumerable<UIElementFilter>? Filters { get; set; }

	/// <summary>
	/// 当前布局配置
	/// </summary>
	public DesignerUIElements Layout { get; set; }
}
