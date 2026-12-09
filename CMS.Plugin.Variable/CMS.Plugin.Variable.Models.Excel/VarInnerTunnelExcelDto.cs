using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarInnerTunnelExcelDto : VarTunnelExcelDto
{
	public VarInnerTunnelExcelDto()
	{
	}

	public VarInnerTunnelExcelDto(VarTunnel tunnel)
		: base(tunnel)
	{
	}

	public new VarTunnel ToEntity()
	{
		return base.ToEntity();
	}
}
