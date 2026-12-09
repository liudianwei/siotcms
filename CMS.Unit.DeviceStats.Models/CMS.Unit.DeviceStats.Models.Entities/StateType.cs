using System;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.DeviceStats.Models.Entities;

/// <summary>
/// 状态类别
/// </summary>
public class StateType : IPrimaryKey<Guid>, ICreationTime, ISortOrder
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
	/// 所属状态ID
	/// </summary>
	public Guid StateId { get; set; }

	/// <summary>
	/// 判断值，唯一
	/// </summary>
	public string Value { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreationTime { get; set; }

	/// <summary>
	/// 优先级，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
