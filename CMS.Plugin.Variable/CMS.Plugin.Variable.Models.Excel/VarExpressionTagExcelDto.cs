using System;
using System.Collections.Generic;
using System.Text.Json;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal class VarExpressionTagExcelDto : VarTagExcelDto
{
	[ExcelColumn(Name = "逻辑表达式", Width = 20.0)]
	public string? Expression { get; set; }

	public VarExpressionTagExcelDto()
	{
	}

	public VarExpressionTagExcelDto(VarTunnel tunnel, VarGroup? group, VarTag tag)
		: base(tunnel, group, tag)
	{
		if (tunnel.Type != VariableType.Expression || tag.Type != VariableType.Expression)
		{
			throw new NotSupportedException();
		}
		ExpressionVariableConfig expressionVariableConfig = tag.Config.Value.Deserialize<ExpressionVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
		Expression = expressionVariableConfig.Expression;
	}

	public VarTag ToEntity(VarTunnel tunnel, VarGroup? group, IExpressionInterpreter expressionInterpreter, Dictionary<string, VarTag> tags)
	{
		VarTag varTag = base.ToEntity(tunnel, group);
		ExpressionVariableConfig expressionVariableConfig = new ExpressionVariableConfig();
		if (string.IsNullOrWhiteSpace(Expression))
		{
			throw new ArgumentException("表达式不能为空");
		}
		expressionVariableConfig.Expression = Expression;
		if (!new VarTagExpressionHelper(expressionInterpreter, tags).TryBuild(varTag.Name, Expression, out VarTagExpressionTree _))
		{
			throw new ArgumentException("表达式存在循环引用");
		}
		varTag.Type = VariableType.Expression;
		varTag.Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(expressionVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return varTag;
	}
}
