using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MiniExcelLibs.Attributes;

namespace CMS.Unit.Alarm.DTO;

public class AlarmPointDTO
{
	/// <summary>
	/// 报警点ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 报警组ID
	/// </summary>
	public Guid GroupID { get; set; }

	/// <summary>
	/// 报警组名称
	/// </summary>
	public virtual string? GroupName { get; set; }

	/// <summary>
	/// 报警点名称
	/// </summary>
	[ExcelColumnName("报警名称", null)]
	public string Name { get; set; }

	/// <summary>
	/// 报警信息
	/// </summary>
	[ExcelColumnName("报警信息", null)]
	public string Content { get; set; }

	/// <summary>
	/// 报警配置
	/// </summary>
	[ExcelColumnName("报警配置", null)]
	public string Expression { get; set; }

	/// <summary>
	/// 报警级别ID
	/// </summary>
	public Guid LevelID { get; set; }

	/// <summary>
	/// 报警级别名称
	/// </summary>
	[ExcelColumnName("报警级别", null)]
	public virtual string? LevelName { get; set; }

	/// <summary>
	/// 报警持续时长，单位为秒
	/// </summary>
	[ExcelColumnName("持续时长", null)]
	public int Delay { get; set; }

	/// <summary>
	/// 报警类别ID列表
	/// </summary>
	public virtual List<Guid> TypeIDs { get; set; } = new List<Guid>();

	/// <summary>
	/// 报警类别名称列表
	/// </summary>
	public virtual List<string> TypeNames { get; set; } = new List<string>();

	/// <summary>
	/// 报警类别逗号Join字符穿
	/// </summary>
	[ExcelColumnName("报警类别", null)]
	public virtual string? TypeNameJoin { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	[ExcelColumnName("备注", null)]
	public string? Remark { get; set; }

	/// <summary>
	/// 根据过程值顺序的表达式，未配置则为空字符串
	/// </summary>
	public List<string> ProcessValues { get; set; } = new List<string>();

	public bool IsEmpty()
	{
		foreach (PropertyInfo item in from prop in GetType().GetProperties()
			where Attribute.IsDefined(prop, typeof(ExcelColumnNameAttribute))
			select prop)
		{
			if (!string.IsNullOrEmpty(item.GetValue(this)?.ToString() ?? ""))
			{
				return false;
			}
		}
		return true;
	}
}
