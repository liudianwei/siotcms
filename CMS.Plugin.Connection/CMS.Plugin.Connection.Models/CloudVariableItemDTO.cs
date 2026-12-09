using System;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Connection.Models;

public class CloudVariableItemDTO
{
	/// <summary>
	/// 上云表中上云变量的唯一标识id
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 序号
	/// </summary>
	public int Index { get; set; }

	/// <summary>
	/// 互联项主键id
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 上云变量的变量名
	/// </summary>
	[ExcelColumnName("云变量名称", null)]
	public string CouldName { get; set; }

	/// <summary>
	/// io或内部变量的变量名
	/// </summary>
	[ExcelColumnName("关联变量", null)]
	public string VariableName { get; set; }

	/// <summary>
	/// io或内部变量的变量描述
	/// </summary>
	[ExcelColumnName("描述", null)]
	public string? Desc { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	[ExcelColumnName("数据类型", null)]
	public string DataType { get; set; }

	/// <summary>
	/// 变量类型
	/// </summary>
	public VariableType? VariableType { get; set; }

	[ExcelColumnName("变量类型", null)]
	public string? VariableTypeStr { get; set; }

	public (bool, string?) Check()
	{
		if (string.IsNullOrEmpty(CouldName))
		{
			return (false, "请填写云变量名称");
		}
		if (!Regex.IsMatch(CouldName, "^[a-zA-Z0-9_?'#().,&%@!-]{1,64}$"))
		{
			return (false, "云变量名<" + CouldName + ">格式错误，请输入长度不超过64，只允许字母、数字、以及_?'#().,&%@!-字符的组合");
		}
		if (string.IsNullOrEmpty(VariableName))
		{
			return (false, "请填写关联变量名称");
		}
		if (string.IsNullOrEmpty(DataType))
		{
			return (false, "请填写数据类型");
		}
		if (!VariableType.HasValue)
		{
			return (false, "请填写变量类型");
		}
		return (true, null);
	}
}
