using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarIOComTagExcelDto : VarIOTagExcelDto
{
	[ExcelColumn(Name = "站点名称", Index = 1, Width = 10.0)]
	public string? SiteName { get; set; }

	[ExcelColumn(Name = "Addr站号", Index = 2, Width = 10.0)]
	public string? SiteNum { get; set; }

	[ExcelColumn(Name = "变量组名", Index = 3, Width = 15.0)]
	public override string? GroupName { get; set; }

	[ExcelColumn(Name = "变量名称", Index = 4, Width = 15.0)]
	public override string? Name { get; set; }

	[ExcelColumn(Name = "变量描述", Index = 5, Width = 20.0)]
	public override string? Description { get; set; }

	[ExcelColumn(Name = "数据类型", Index = 6, Width = 15.0)]
	public override string? DataType { get; set; }

	public VarIOComTagExcelDto()
	{
	}

	public VarIOComTagExcelDto(VarTunnel tunnel, VarTunnel subTunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (subTunnel.TypeTag != "SUB")
		{
			throw new NotSupportedException();
		}
		SiteName = subTunnel.Name;
		IOSubComTunnelConfig iOSubComTunnelConfig = subTunnel.Config.Value.Deserialize<IOSubComTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		SiteNum = iOSubComTunnelConfig.Address;
	}
}
