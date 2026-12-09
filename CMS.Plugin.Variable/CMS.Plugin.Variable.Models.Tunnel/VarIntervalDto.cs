using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tunnel;

/// <summary>
/// 通道采集间隔
/// </summary>
public class VarIntervalDto
{
	/// <summary>
	/// Id
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 采集间隔
	/// </summary>
	public int Interval { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enable { get; set; }

	/// <summary>
	/// 是否相同
	/// </summary>
	/// <param name="entity"></param>
	/// <returns></returns>
	public bool IsSame(VarInterval entity)
	{
		if (Interval == entity.Interval && Sort == entity.Sort)
		{
			return Enable == entity.Enable;
		}
		return false;
	}

	/// <summary>
	/// 检查采集间隔
	/// </summary>
	/// <param name="dtos"></param>
	/// <param name="existIntervals"></param>
	/// <returns></returns>
	public static (bool, string) Check(VarIntervalDto[] dtos)
	{
		if (dtos.Length < 3)
		{
			return (false, "采集间隔数量不能少于3个");
		}
		List<IGrouping<int, VarIntervalDto>> source = (from x in dtos
			group x by x.Interval into x
			where x.Count() > 1
			select x).ToList();
		if (source.Any())
		{
			return (false, "采集间隔" + string.Join('，', source.Select((IGrouping<int, VarIntervalDto> x) => x.Key)) + "重复");
		}
		foreach (VarIntervalDto varIntervalDto in dtos)
		{
			if (varIntervalDto.Interval <= 0)
			{
				return (false, "采集间隔必须大于0");
			}
			if (varIntervalDto.Interval % 10 != 0)
			{
				return (false, "采集间隔必须是10的倍数");
			}
		}
		return (true, string.Empty);
	}
}
