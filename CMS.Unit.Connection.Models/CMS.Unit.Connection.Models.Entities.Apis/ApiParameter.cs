using System;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// API参数
/// </summary>
public class ApiParameter : ParameterBase, ISortableTreeEntity, ISortableEntity, IEntity
{
	/// <summary>
	/// 所属API接口ID
	/// </summary>
	public Guid ApiId { get; set; }

	/// <summary>
	/// 上级参数ID
	/// </summary>
	public Guid? ParentId { get; set; }

	/// <summary>
	/// 是否请求参数，否则为响应参数
	/// </summary>
	public bool Request { get; set; }

	/// <summary>
	/// 是否系统内置属性
	/// </summary>
	public bool Systematic { get; set; }

	/// <summary>
	/// 是否禁用
	/// </summary>
	public bool Disabled { get; set; }

	/// <summary>
	/// 是否启用属性
	/// </summary>
	public bool AttributesEnabled { get; set; }
}
