using System;
using CMS.Framework.Repository.Entities;
using CMS.Unit.Connection.Models.Enums.Apis;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// API接口配置
/// </summary>
public class ApiConfig : TimeEntityBase, ISortableEntity, IEntity
{
	/// <summary>
	/// 主键ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 所属API服务ID
	/// </summary>
	public Guid ApiServiceId { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 请求方法
	/// </summary>
	public HttpMethod Method { get; set; }

	/// <summary>
	/// 请求地址，相对地址
	/// </summary>
	public string Url { get; set; } = string.Empty;

	/// <summary>
	/// 请求ContentType
	/// </summary>
	public string? RequestContentType { get; set; } = string.Empty;

	/// <summary>
	/// 请求Body示例
	/// </summary>
	public string? RequestBodyExample { get; set; }

	/// <summary>
	/// 响应ContentType
	/// </summary>
	public string? ResponseContentType { get; set; } = string.Empty;

	/// <summary>
	/// 响应Body示例
	/// </summary>
	public string? ResponseBodyExample { get; set; }

	/// <summary>
	/// 排序，小的在前
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 是否模拟状态
	/// </summary>
	public bool Mocked { get; set; }
}
