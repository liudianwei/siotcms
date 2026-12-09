using CMS.Unit.Connection.Models.Enums;

namespace CMS.Plugin.Connection.Models;

public class SaveTableItemDTO
{
	/// <summary>
	/// 动作, 查询 = 1,插入 = 2, 修改 = 3
	/// </summary>
	public ActionType ActionType { get; set; }

	/// <summary>
	/// 筛选
	/// </summary>
	public Filter[][]? Filters { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public Sort[]? Sorts { get; set; }

	/// <summary>
	/// 映射
	/// </summary>
	public Mapping[]? Mappings { get; set; }
}
