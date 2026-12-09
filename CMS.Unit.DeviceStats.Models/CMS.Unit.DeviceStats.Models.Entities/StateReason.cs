using System;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.DeviceStats.Models.Entities;

/// <summary>
/// 状态原因
/// </summary>
public class StateReason : IPrimaryKey<Guid>, ICreationTime, ISortOrder
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 停机类别ID
	/// </summary>
	public Guid TypeId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreationTime { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
