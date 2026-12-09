using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Dtos.Commons;

/// <summary>
/// 排序
/// </summary>
public struct Sorting
{
	/// <summary>
	/// 字段
	/// </summary>
	public string Field { get; set; }

	/// <summary>
	/// 排序类型
	/// </summary>
	public SortType Type { get; set; }

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="field">字段</param>
	/// <param name="type">类型</param>
	public Sorting(string field, SortType type)
	{
		Field = field;
		Type = type;
	}
}
