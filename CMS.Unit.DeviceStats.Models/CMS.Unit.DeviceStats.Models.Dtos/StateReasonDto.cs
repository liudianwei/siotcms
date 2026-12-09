using System;

namespace CMS.Unit.DeviceStats.Models.Dtos;

/// <summary>
/// 状态原因DTO
/// </summary>
public class StateReasonDto : ICloneable
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 停机类别ID
	/// </summary>
	public Guid TypeId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 排序号，小的在前
	/// </summary>
	public int SortOrder { get; set; }

	/// <summary>
	/// 浅度克隆
	/// </summary>
	/// <returns></returns>
	public object Clone()
	{
		return MemberwiseClone();
	}
}
