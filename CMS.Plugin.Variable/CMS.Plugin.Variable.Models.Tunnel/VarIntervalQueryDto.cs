using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tunnel;

/// <summary>
/// 采集间隔查询结果
/// </summary>
public class VarIntervalQueryDto : VarInterval
{
	/// <summary>
	/// 已使用数量
	/// </summary>
	public int UsedCount { get; set; }

	/// <summary>
	/// 从实体创建
	/// </summary>
	/// <param name="entity"></param>
	/// <param name="usedCount"></param>
	/// <returns></returns>
	public static VarIntervalQueryDto FromEntity(VarInterval entity, int usedCount)
	{
		return new VarIntervalQueryDto
		{
			Id = entity.Id,
			TunnelId = entity.TunnelId,
			Interval = entity.Interval,
			Sort = entity.Sort,
			Enable = entity.Enable,
			CreateTime = entity.CreateTime,
			UpdateTime = entity.UpdateTime,
			UsedCount = usedCount
		};
	}
}
