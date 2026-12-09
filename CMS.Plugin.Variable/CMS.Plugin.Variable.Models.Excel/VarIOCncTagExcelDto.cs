using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarIOCncTagExcelDto : VarIOTagExcelDto
{
	[ExcelColumn(Name = "子通道名称", Index = 1, Width = 10.0)]
	public string? SubTunnelName { get; set; }

	[ExcelColumn(Name = "子通道类型", Index = 2, Width = 10.0)]
	public string? SubTunnelType { get; set; }

	[ExcelColumn(Name = "变量组名", Index = 3, Width = 15.0)]
	public override string? GroupName { get; set; }

	[ExcelColumn(Name = "变量名称", Index = 4, Width = 15.0)]
	public override string? Name { get; set; }

	[ExcelColumn(Name = "变量描述", Index = 5, Width = 20.0)]
	public override string? Description { get; set; }

	[ExcelColumn(Name = "数据类型", Index = 6, Width = 15.0)]
	public override string? DataType { get; set; }

	public VarIOCncTagExcelDto()
	{
	}

	public VarIOCncTagExcelDto(VarTunnel tunnel, VarTunnel subTunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (subTunnel.TypeTag != "SUB")
		{
			throw new NotSupportedException();
		}
		SubTunnelName = subTunnel.Name;
		IOSubCncTunnelConfig iOSubCncTunnelConfig = subTunnel.Config.Value.Deserialize<IOSubCncTunnelConfig>(VariableConsts.VariableConfigSerializerOptions);
		SubTunnelType = iOSubCncTunnelConfig.CncType;
	}
}
