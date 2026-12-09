using System;
using CMS.Framework.Repository.Entities;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// API服务配置
/// </summary>
public class ApiServiceConfig : TimeEntityBase, IEntity
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 互联名称/API服务名称
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 接口类型
	/// </summary>
	public ApiType ApiType { get; set; }

	/// <summary>
	/// 服务地址/或前缀
	/// </summary>
	public string Url { get; set; }

	/// <summary>
	/// 超时时长，单位为秒
	/// </summary>
	public int TimeoutDuration { get; set; }

	/// <summary>
	/// 重试次数
	/// </summary>
	public int RetryCount { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 排序，小的在前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; }
}
