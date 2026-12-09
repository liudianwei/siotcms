using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Group;

/// <summary>
/// 变量组
/// </summary>
public class VarGroupCreateDto : VarGroupDto
{
	/// <summary>
	/// 复制配置
	/// </summary>
	public VarCopyConfig? CopyConfig { get; set; }

	/// <summary>
	/// 校验DTO
	/// </summary>
	public override CheckResult Check(int? id, int tunnelId, IEnumerable<VarGroup> existGroups)
	{
		CheckResult checkResult = base.Check(id, tunnelId, existGroups);
		if (!checkResult.Result)
		{
			return checkResult;
		}
		if (CopyConfig != null)
		{
			if (existGroups.FirstOrDefault((VarGroup x) => x.Id == CopyConfig.CopyFromId) == null)
			{
				return CheckResult.Fail("复制源变量组不存在");
			}
			if (string.IsNullOrWhiteSpace(CopyConfig.NewValue))
			{
				return CheckResult.Fail("值不能为空");
			}
			if (CopyConfig.Rule == VarCopyRule.Replace && string.IsNullOrWhiteSpace(CopyConfig.OldValue))
			{
				return CheckResult.Fail("原名称不能为空");
			}
		}
		return CheckResult.Success();
	}
}
