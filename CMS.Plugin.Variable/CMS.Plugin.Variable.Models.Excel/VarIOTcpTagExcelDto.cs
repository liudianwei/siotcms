using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarIOTcpTagExcelDto : VarIOTagExcelDto
{
	public VarIOTcpTagExcelDto()
	{
	}

	public VarIOTcpTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
	}
}
