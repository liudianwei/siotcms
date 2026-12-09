namespace CMS.Unit.Connection.Models.Entities.Apis;

/// <summary>
/// 支持排序的实体接口
/// </summary>
public interface ISortableEntity : IEntity
{
	/// <summary>
	/// 排序号，越小越靠前
	/// </summary>
	int Sort { get; set; }
}
