using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Variable.Protocol;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tunnel;

/// <summary>
/// 通道创建DTO
/// </summary>
public class VarTunnelCreateDto : VarTunnelDto
{
	/// <summary>
	/// 复制配置
	/// </summary>
	public VarCopyConfig? CopyConfig { get; set; }

	/// <summary>
	/// 校验DTO
	/// </summary>
	public override CheckResult Check(int? id, ProtocolCache protocolCache, IEnumerable<VarTunnel> existTunnels)
	{
		CheckResult checkResult = base.Check(id, protocolCache, existTunnels);
		if (!checkResult.Result)
		{
			return checkResult;
		}
		if (CopyConfig != null)
		{
			VarTunnel varTunnel = existTunnels.FirstOrDefault((VarTunnel x) => x.Id == CopyConfig.CopyFromId);
			if (varTunnel == null)
			{
				return CheckResult.Fail("复制源通道不存在");
			}
			if (varTunnel.Type != Type)
			{
				return CheckResult.Fail("复制源通道类型不一致");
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
