using System;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal abstract class VarTunnelExcelDto : VarExcelDto
{
	[ExcelColumn(Name = "通道名称", Index = 0, Width = 15.0)]
	public string? Name { get; set; }

	[ExcelColumn(Name = "通道描述", Index = 1, Width = 20.0)]
	public string? Description { get; set; }

	[ExcelColumn(Name = "通道类型", Index = 2, Width = 15.0)]
	public string? Type { get; set; }

	public override bool IsEmpty
	{
		get
		{
			if (Name == null)
			{
				return Type == null;
			}
			return false;
		}
	}

	public VarTunnelExcelDto()
	{
	}

	public VarTunnelExcelDto(VarTunnel tunnel)
	{
		Name = tunnel.Name;
		Description = tunnel.Description;
		Type = VariableTypeConverter.ToString(tunnel.Type);
	}

	protected virtual VarTunnel ToEntity()
	{
		VarTunnel varTunnel = new VarTunnel();
		if (string.IsNullOrWhiteSpace(Name))
		{
			throw new ArgumentException("通道名称不能为空");
		}
		varTunnel.Name = Name;
		if (string.IsNullOrWhiteSpace(Type))
		{
			throw new ArgumentException("通道类型不能为空");
		}
		VariableType? variableType = VariableTypeConverter.FromString(Type);
		if (!variableType.HasValue)
		{
			throw new ArgumentException("通道类型<" + Type + ">错误");
		}
		varTunnel.Type = variableType.Value;
		varTunnel.Description = Description;
		return varTunnel;
	}
}
