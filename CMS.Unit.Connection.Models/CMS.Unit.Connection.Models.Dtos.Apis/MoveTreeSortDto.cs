namespace CMS.Unit.Connection.Models.Dtos.Apis;

/// <summary>
/// 更新树形结构排序DTO
/// </summary>
public class MoveTreeSortDto : UpdateSortDto
{
	/// <summary>
	/// 是否将被移动对象作为参考对象的最后一个子节点
	/// 当此值为true时，Upper将被忽略
	/// </summary>
	public bool AsChild { get; set; }
}
