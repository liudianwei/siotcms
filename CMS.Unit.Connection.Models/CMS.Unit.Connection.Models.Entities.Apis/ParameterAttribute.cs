using System;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 参数属性
/// </summary>
public class ParameterAttribute : TimeEntityBase, ISortableEntity, IEntity
{
	/// <summary>
	/// ID
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 参数ID
	/// </summary>
	public Guid ParameterId { get; set; }

	/// <summary>
	/// 参数名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 表达式
	/// </summary>
	public string? Value { get; set; }

	/// <summary>
	/// 排序号，越小越靠前
	/// </summary>
	public int Sort { get; set; }
}
