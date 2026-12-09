using System;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 停机类别DTO
/// </summary>
public class StateTypeDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 所属状态ID
	/// </summary>
	public Guid StateId { get; set; }

	/// <summary>
	/// 所属状态名称
	/// </summary>
	public string? StateName { get; set; }

	/// <summary>
	/// 判断值，唯一
	/// </summary>
	public string Value { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
