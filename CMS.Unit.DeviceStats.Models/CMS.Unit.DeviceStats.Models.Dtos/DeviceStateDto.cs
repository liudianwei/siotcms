using System;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 设备状态DTO
/// </summary>
public class DeviceStateDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid? Id { get; set; }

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
}
