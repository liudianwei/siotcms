namespace CMS.Unit.RuntimeValue.Models;

public class VariableReferenceRecord
{
	/// <summary>
	/// 查询关键字
	/// </summary>
	public string Key { get; set; }

	/// <summary>
	/// 模块名称
	/// </summary>
	public string ModuleName { get; set; }

	/// <summary>
	/// 分组名称
	/// </summary>
	public string GroupName { get; set; }

	/// <summary>
	/// 引用类型
	/// </summary>
	public string Type { get; set; }

	/// <summary>
	/// 位置描述
	/// </summary>
	public string LocationDescription { get; set; }
}
