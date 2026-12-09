using System;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal abstract class VarTagExcelDto : VarExcelDto
{
	[ExcelColumn(Name = "通道名称", Index = 0, Width = 15.0)]
	public virtual string? TunnelName { get; set; }

	[ExcelColumn(Name = "变量组名", Index = 1, Width = 15.0)]
	public virtual string? GroupName { get; set; }

	[ExcelColumn(Name = "变量名称", Index = 2, Width = 15.0)]
	public virtual string? Name { get; set; }

	[ExcelColumn(Name = "变量描述", Index = 3, Width = 20.0)]
	public virtual string? Description { get; set; }

	[ExcelColumn(Name = "数据类型", Index = 4, Width = 15.0)]
	public virtual string? DataType { get; set; }

	public override bool IsEmpty
	{
		get
		{
			if (TunnelName == null && GroupName == null)
			{
				return Name == null;
			}
			return false;
		}
	}

	public VarTagExcelDto()
	{
	}

	public VarTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
	{
		TunnelName = tunnel.Name;
		if (group != null)
		{
			GroupName = group.Name;
		}
		Name = tag.Name;
		Description = tag.Description;
		DataType = VariableDataTypeConverter.ToTypeString(tag.DataType);
	}

	protected virtual VarTag ToEntity(VarTunnel tunnel, VarGroup? group)
	{
		VarTag varTag = new VarTag();
		varTag.TunnelId = tunnel.Id;
		if (!string.IsNullOrWhiteSpace(GroupName))
		{
			if (group == null || group.Name != GroupName)
			{
				throw new ArgumentException("变量组错误");
			}
			varTag.GroupId = group.Id;
		}
		if (string.IsNullOrWhiteSpace(Name))
		{
			throw new ArgumentException("变量名称不能为空");
		}
		if (!Regex.IsMatch(Name, "^(?:[一-龥]|[a-zA-Z_])[a-zA-Z0-9_一-龥]*$"))
		{
			throw new ArgumentException("变量名称<" + Name + ">格式错误，允许中文、字母、数字、下划线中的一种或多种，且不能以数字开头");
		}
		varTag.Name = Name;
		varTag.Description = Description;
		if (string.IsNullOrWhiteSpace(DataType))
		{
			throw new ArgumentException("数据类型不能为空");
		}
		VariableDataType variableDataType = VariableDataTypeConverter.FromTypeString(DataType);
		if (variableDataType == VariableDataType.None)
		{
			throw new ArgumentException("数据类型<" + DataType + ">错误");
		}
		varTag.DataType = variableDataType;
		return varTag;
	}
}
