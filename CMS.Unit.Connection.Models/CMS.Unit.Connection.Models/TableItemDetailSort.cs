using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

public class TableItemDetailSort
{
	/// <summary>
	/// 关键列
	/// </summary>
	public string DisplayName { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public SortType SortType { get; set; }
}
