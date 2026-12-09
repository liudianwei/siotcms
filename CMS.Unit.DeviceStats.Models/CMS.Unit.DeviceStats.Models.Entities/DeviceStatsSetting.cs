using System;
using CMS.Framework.Models.Interfaces;
using CMS.Unit.DeviceStats.Models.Enums;

namespace CMS.Unit.DeviceStats.Models.Entities;

/// <summary>
/// 设备运行统计配置信息
/// </summary>
public class DeviceStatsSetting : IPrimaryKey<Guid>, ICreationTime, IUpdateTime
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 启用 累计状态时长
	/// </summary>
	public bool State { get; set; } = true;

	/// <summary>
	/// 启用 综合效率OEE
	/// </summary>
	public bool Oee { get; set; }

	/// <summary>
	/// 启用 状态原因分析
	/// </summary>
	public bool StateReason { get; set; }

	/// <summary>
	/// 实时范围表达式
	/// </summary>
	public string? RealTimeRange { get; set; }

	/// <summary>
	/// 数据清零表达式
	/// </summary>
	public string? DataClear { get; set; }

	/// <summary>
	/// 状态变量类型
	/// </summary>
	public StateVariableType StateVariableType { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreationTime { get; set; }

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; }
}
