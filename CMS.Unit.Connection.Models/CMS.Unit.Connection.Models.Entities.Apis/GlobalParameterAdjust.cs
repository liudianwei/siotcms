using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 全局参数在API中的调整
/// </summary>
public class GlobalParameterAdjust : TimeEntityBase, IEntity
{
	/// <summary>
	/// ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 关联的全局参数ID
	/// </summary>
	public Guid GlobalParameterId { get; set; }

	/// <summary>
	/// 所在API的ID
	/// </summary>
	public Guid ApiId { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enabled { get; set; } = true;
}
