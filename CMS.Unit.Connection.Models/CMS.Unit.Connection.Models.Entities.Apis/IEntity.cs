using System;

namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 带GUID标识的实体接口
/// </summary>
public interface IEntity
{
	/// <summary>
	/// 主键标识
	/// </summary>
	Guid Id { get; set; }
}
