using System;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 设备分类DTO
/// </summary>
public class DeviceTypeDto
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
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }
}
