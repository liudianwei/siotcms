using System;
using System.Text.Json;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarInnerTagExcelDto : VarTagExcelDto
{
	[ExcelColumn(Name = "初始值类型", Width = 10.0)]
	public string? InitType { get; set; }

	[ExcelColumn(Name = "设定值", Width = 15.0)]
	public string? SetValue { get; set; }

	[ExcelColumn(Name = "作用域", Width = 10.0)]
	public string? ScopeType { get; set; }

	public VarInnerTagExcelDto()
	{
	}

	public VarInnerTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (tunnel.Type != VariableType.Inner || tag.Type != VariableType.Inner)
		{
			throw new NotSupportedException();
		}
		InnerVariableConfig innerVariableConfig = tag.Config.Value.Deserialize<InnerVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		InitType = InitValueTypeConvertor.ToString(innerVariableConfig.InitType);
		SetValue = innerVariableConfig.SetValue;
		ScopeType = VariableScopeTypeConvertor.ToString(innerVariableConfig.ScopeType);
	}

	public new VarTag ToEntity(VarTunnel tunnel, VarGroup? group)
	{
		VarTag varTag = base.ToEntity(tunnel, group);
		InnerVariableConfig innerVariableConfig = new InnerVariableConfig();
		if (!string.IsNullOrWhiteSpace(InitType))
		{
			InitValueType? initValueType = InitValueTypeConvertor.FromString(InitType);
			if (!initValueType.HasValue)
			{
				throw new ArgumentException("初始值类型<" + InitType + ">错误");
			}
			innerVariableConfig.InitType = initValueType.Value;
		}
		else
		{
			innerVariableConfig.InitType = InitValueType.None;
		}
		if (innerVariableConfig.InitType == InitValueType.Set)
		{
			if (string.IsNullOrWhiteSpace(SetValue))
			{
				throw new ArgumentException("设定值不能为空");
			}
			if (!VarValueConverter.Check(SetValue, varTag.DataType, null).Succeed)
			{
				throw new ArgumentException("设定值<" + SetValue + ">错误");
			}
			innerVariableConfig.SetValue = SetValue;
		}
		if (!string.IsNullOrWhiteSpace(ScopeType))
		{
			VariableScopeType? variableScopeType = VariableScopeTypeConvertor.FromString(ScopeType);
			if (!variableScopeType.HasValue)
			{
				throw new ArgumentException("作用域<" + ScopeType + ">错误");
			}
			innerVariableConfig.ScopeType = variableScopeType.Value;
			varTag.ScopeType = variableScopeType.Value;
		}
		else
		{
			innerVariableConfig.ScopeType = VariableScopeType.Server;
			varTag.ScopeType = VariableScopeType.Server;
		}
		varTag.Type = VariableType.Inner;
		varTag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(innerVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTag;
	}
}
