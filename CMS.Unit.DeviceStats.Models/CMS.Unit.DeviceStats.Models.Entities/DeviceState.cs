using System;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.DeviceStats.Models.Entities;

/// <summary>
/// 设备状态
/// </summary>
public class DeviceState : IPrimaryKey<Guid>, ICreationTime, IUpdateTime, ISortOrder
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 系统名称
	/// </summary>
	public string SystemName { get; set; }

	/// <summary>
	/// 状态名称
	/// </summary>
	public string StateName { get; set; }

	/// <summary>
	/// 状态值
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }

	/// <summary>
	/// 是否系统状态
	/// </summary>
	public bool Systematic { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreationTime { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }
}
