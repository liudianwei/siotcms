using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

public class TableItemAction
{
	/// <summary>
	/// 动作
	/// </summary>
	public ActionType ActionType { get; set; }

	public string? MainSql { get; set; }

	public string? SortSql { get; set; }

	public string? FilterSql { get; set; }

	/// <summary>
	/// MainSql参数:key-&gt;变量名,value-&gt;是否值类型
	/// </summary>
	public ICollection<KeyValuePair<string, bool>>? MainSqlParams { get; set; }

	/// <summary>
	/// FilterSql参数:key-&gt;变量名,value-&gt;是否值类型
	/// </summary>
	public ICollection<KeyValuePair<string, bool>>? FilterSqlParams { get; set; }

	/// <summary>
	/// 关联变量
	/// </summary>
	public TableItemActionAssignment? Assignment { get; set; }

	public bool IsNullAssignment()
	{
		if (Assignment == null)
		{
			return true;
		}
		if ((Assignment.IoAssignments == null || !Assignment.IoAssignments.Any()) && (Assignment.InnerAssignments == null || !Assignment.InnerAssignments.Any()) && (Assignment.SystemAssignments == null || !Assignment.SystemAssignments.Any()))
		{
			return true;
		}
		return false;
	}
}
