using System;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 支持排序的树形结构实体接口
/// </summary>
public interface ISortableTreeEntity : ISortableEntity, IEntity
{
	/// <summary>
	/// 上级ID
	/// </summary>
	Guid? ParentId { get; set; }
}
