using System.ComponentModel.DataAnnotations;

namespace CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;

/// <summary>
/// API服务配置输入基类
/// </summary>
public abstract class ApiServiceConfigInputBaseDto
{
	/// <summary>
	/// 互联名称/API服务名称
	/// </summary>
	[Required]
	public string Name { get; set; }

	/// <summary>
	/// 服务地址/或前缀
	/// </summary>
	[Required]
	public string Url { get; set; }

	/// <summary>
	/// 超时时长，单位为秒
	/// </summary>
	[Required]
	[Range(1, 600)]
	public int TimeoutDuration { get; set; }

	/// <summary>
	/// 重试次数
	/// </summary>
	[Required]
	[Range(0, 100)]
	public int RetryCount { get; set; }

	/// <summary>
	/// 备注
	/// </summary>
	public string? Description { get; set; }
}
