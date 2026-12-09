using System;
using CMS.Framework.Models.Interfaces;
using CMS.Framework.Repository.Entities;
using CMS.Unit.Alarm.Models.Enums;

namespace CMS.Unit.Alarm.Models;

/// <summary>
/// 报警过程值配置
/// </summary>
public class AlarmProcessValueConfig : TimeEntityBase, IPrimaryKey<Guid>, ISortOrder
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 类型
	/// </summary>
	public FieldType DataType { get; set; } = FieldType.文本;

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
