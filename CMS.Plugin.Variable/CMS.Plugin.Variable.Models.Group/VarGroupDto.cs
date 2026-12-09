using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Group;

/// <summary>
/// 变量组
/// </summary>
public class VarGroupDto
{
	/// <summary>
	/// 变量组名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 校验DTO
	/// </summary>
	public virtual CheckResult Check(int? id, int tunnelId, IEnumerable<VarGroup> existGroups)
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return CheckResult.Fail("变量组名称不能为空");
		}
		if (existGroups.Any((VarGroup p) => p.Name.Trim() == Name.Trim() && (!id.HasValue || p.Id != id) && p.TunnelId == tunnelId))
		{
			return CheckResult.Fail("变量组名称不能重复");
		}
		return CheckResult.Success();
	}
}
