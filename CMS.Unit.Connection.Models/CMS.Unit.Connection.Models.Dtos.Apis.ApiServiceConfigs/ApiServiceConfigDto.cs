using System;
using System.ComponentModel.DataAnnotations;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;

/// <summary>
/// API服务配置DTO
/// </summary>
public class ApiServiceConfigDto : IDto
{
	/// <summary>
	/// 主键ID
	/// </summary>
	[Required]
	public Guid Id { get; set; }

	/// <summary>
	/// 互联名称/API服务名称
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// API类型
	/// </summary>
	[Required]
	public ApiType ApiType { get; set; }

	/// <summary>
	/// 服务地址/或前缀
	/// </summary>
	[Required]
	public string Url { get; set; }

	/// <summary>
	/// 超时时长，单位为秒
	/// </summary>
	[Required]
	public int TimeoutDuration { get; set; }

	/// <summary>
	/// 重试次数
	/// </summary>
	[Required]
	public int RetryCount { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 排序，小的在前
	/// </summary>
	[Required]
	public int Sort { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	[Required]
	public bool Enabled { get; set; }
}
