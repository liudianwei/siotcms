using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

public class TableItemDetail
{
	/// <summary>
	/// 动作
	/// </summary>
	public ActionType ActionType { get; set; }

	/// <summary>
	/// 筛选
	/// </summary>
	public ICollection<ICollection<TableItemDetailFilter>>? Filters { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public ICollection<TableItemDetailSort>? Sorts { get; set; }

	/// <summary>
	/// 映射
	/// </summary>
	public TableItemDetailMapping? Mapping { get; set; }

	public bool IsNullMapping()
	{
		if (Mapping == null)
		{
			return true;
		}
		if ((Mapping.IoMappings == null || !Mapping.IoMappings.Any()) && (Mapping.InnerMappings == null || !Mapping.InnerMappings.Any()) && (Mapping.SystemMappings == null || !Mapping.SystemMappings.Any()))
		{
			return true;
		}
		return false;
	}
}
