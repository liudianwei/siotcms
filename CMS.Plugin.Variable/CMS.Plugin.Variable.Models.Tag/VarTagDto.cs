using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS.Framework.Expression;
using CMS.Framework.Expression.Abstractions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Models.Tag;

/// <summary>
/// 变量
/// </summary>
public class VarTagDto
{
	/// <summary>
	/// 变量组Id
	/// </summary>
	public int? GroupId { get; set; }

	/// <summary>
	/// 序号
	/// </summary>
	public int? Index { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 变量描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 变量配置
	/// </summary>
	public JsonElement? Config { get; set; }

	/// <summary>
	/// 变量数据类型
	/// </summary>
	public int Type { get; set; }

	/// <summary>
	/// 变量数据类型定义
	/// </summary>
	public VariableRefTypeContent? TypeContent { get; set; }

	/// <summary>
	/// 变量作用域
	/// </summary>
	public VariableScopeType? ScopeType { get; set; }

	/// <summary>
	/// 目标通道ID（当在父Tunnel下创建Tag时指定具体的子Tunnel）
	/// </summary>
	public int? TunnelId { get; set; }

	/// <summary>
	/// 校验DTO
	/// </summary>
	public CheckResult Check(int? id, VariableType type, ProtocolInfo? protocol, IEnumerable<VarTag> existTags, IEnumerable<int> existIntervals, IExpressionInterpreter interpreter, IServiceProvider serviceProvider)
	{
		string text = (Index.HasValue ? $"序号<{Index}>" : string.Empty);
		try
		{
			if (string.IsNullOrWhiteSpace(Name))
			{
				throw new ArgumentException("变量名不可为空，请重新输入");
			}
			if (existTags.Any((VarTag p) => p.Name.Trim() == Name && (!id.HasValue || p.Id != id)))
			{
				throw new ArgumentException("变量名<" + Name + ">已存在，请重新输入");
			}
			if (!Regex.IsMatch(Name, "^(?:[一-龥]|[a-zA-Z_])[a-zA-Z0-9_一-龥]*$"))
			{
				throw new ArgumentException("变量名<" + Name + ">格式错误，请输入中文、字母、数字、下划线中的一种或多种，且不能以数字开头");
			}
			VariableDataType variableDataType = ((Type < 10000) ? VariableDataTypeConverter.FromTypeIndex(Type) : VariableDataType.Object);
			switch (variableDataType)
			{
			case VariableDataType.None:
				throw new ArgumentException($"变量类型<{Type}>不存在");
			case VariableDataType.Array:
				if (TypeContent == null)
				{
					throw new ArgumentException("变量类型为数组时，类型定义不能为空");
				}
				break;
			}
			if (!Config.HasValue)
			{
				throw new ArgumentException("变量配置不存在");
			}
			switch (type)
			{
			case VariableType.IO:
			{
				IOVariableConfig iOVariableConfig = Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (iOVariableConfig == null)
				{
					throw new ArgumentException("Config");
				}
				if (protocol == null)
				{
					throw new ArgumentNullException("protocol");
				}
				if (string.IsNullOrWhiteSpace(iOVariableConfig.Address))
				{
					throw new ArgumentException("变量地址不能为空");
				}
				if (!VariableDataType.ReferenceTypes.HasFlag(variableDataType) && !string.IsNullOrWhiteSpace(protocol.AddressRule) && !Regex.IsMatch(iOVariableConfig.Address, protocol.AddressRule))
				{
					throw new ArgumentException("变量地址<" + iOVariableConfig.Address + ">错误");
				}
				if (!existIntervals.Contains(iOVariableConfig.Interval))
				{
					throw new ArgumentException($"采集间隔<{iOVariableConfig.Interval}>不存在或已禁用");
				}
				if (VariableDataType.StringTypes.HasFlag(variableDataType))
				{
					if (!iOVariableConfig.StringLength.HasValue)
					{
						throw new ArgumentException("字符长度不能为空");
					}
					if (iOVariableConfig.StringLength < 1 || iOVariableConfig.StringLength > 255)
					{
						throw new ArgumentException($"字符长度<{iOVariableConfig.StringLength}>超出范围1-255");
					}
				}
				else
				{
					iOVariableConfig.StringLength = null;
				}
				if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(variableDataType))
				{
					if (!iOVariableConfig.Zoom.HasValue)
					{
						throw new ArgumentException("缩放比不能为空");
					}
					if (iOVariableConfig.Zoom <= 0.0)
					{
						throw new ArgumentException($"缩放比<{iOVariableConfig.Zoom}>错误");
					}
					if (iOVariableConfig.Digit.HasValue && iOVariableConfig.Digit < 0)
					{
						throw new ArgumentException($"小数位数<{iOVariableConfig.Digit}>错误");
					}
				}
				else
				{
					iOVariableConfig.Zoom = null;
					iOVariableConfig.Digit = null;
				}
				Config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(iOVariableConfig, VariableConsts.VariableConfigSerializerOptions));
				break;
			}
			case VariableType.Share:
				if (string.IsNullOrWhiteSpace((Config.Value.Deserialize<ShareVariableConfig>(VariableConsts.VariableConfigSerializerOptions) ?? throw new ArgumentException("Config")).ShareTag))
				{
					throw new ArgumentException("访问变量不能为空");
				}
				break;
			case VariableType.Inner:
			{
				InnerVariableConfig innerVariableConfig = Config.Value.Deserialize<InnerVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (innerVariableConfig == null)
				{
					throw new ArgumentException("Config");
				}
				if (innerVariableConfig.InitType == InitValueType.Set)
				{
					if (string.IsNullOrWhiteSpace(innerVariableConfig.SetValue))
					{
						throw new ArgumentException("设定值不能为空");
					}
					if (VariableDataType.IntegerTypes.HasFlag(variableDataType) && !ulong.TryParse(innerVariableConfig.SetValue, out var _) && !long.TryParse(innerVariableConfig.SetValue, out var _))
					{
						throw new ArgumentException("设定值<" + innerVariableConfig.SetValue + ">错误");
					}
					if (!VarValueConverter.Check(innerVariableConfig.SetValue, variableDataType, null).Succeed)
					{
						throw new ArgumentException("设定值<" + innerVariableConfig.SetValue + ">错误");
					}
				}
				if (!ScopeType.HasValue)
				{
					ScopeType = innerVariableConfig.ScopeType;
				}
				break;
			}
			case VariableType.Expression:
			{
				ExpressionVariableConfig expressionVariableConfig = Config.Value.Deserialize<ExpressionVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (expressionVariableConfig == null)
				{
					throw new ArgumentException("Config");
				}
				if (string.IsNullOrWhiteSpace(expressionVariableConfig.Expression))
				{
					throw new ArgumentException("表达式不能为空");
				}
				string expression = interpreter.PrepareExpression(expressionVariableConfig.Expression);
				string[] source = interpreter.DetectParameter(expression);
				IEnumerable<string> enumerable = source.Where((string p) => !existTags.Any((VarTag x) => x.Name == p));
				if (enumerable.Count() > 0)
				{
					throw new ArgumentException("表达式包含未知变量" + string.Join("，", enumerable));
				}
				if (!new VarTagExpressionHelper(interpreter, existTags.ToDictionary((VarTag x) => x.Name, (VarTag x) => x)).TryBuild(Name, expressionVariableConfig.Expression, out VarTagExpressionTree _))
				{
					throw new ArgumentException("表达式存在循环引用");
				}
				ExpressionParameter[] parameters = source.Select((string x) => GetExpressionVerifyParameter(existTags.First((VarTag p) => p.Name == x))).ToArray();
				ExpressionVerifyResult expressionVerifyResult;
				if (VariableDataType.Bool.HasFlag(variableDataType))
				{
					expressionVerifyResult = interpreter.VerifyExpression(expression, typeof(bool?), parameters);
				}
				else if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(variableDataType))
				{
					expressionVerifyResult = interpreter.VerifyExpression(expression, typeof(decimal?), parameters);
				}
				else if (VariableDataType.DateTimeTypes.HasFlag(variableDataType))
				{
					expressionVerifyResult = interpreter.VerifyExpression(expression, typeof(DateTime?), parameters);
				}
				else
				{
					if (!VariableDataType.StringTypes.HasFlag(variableDataType))
					{
						throw new ArgumentException($"表达式不支持{variableDataType}");
					}
					expressionVerifyResult = interpreter.VerifyExpression(expression, typeof(string), parameters);
				}
				if (!expressionVerifyResult.Success)
				{
					throw new ArgumentException("表达式校验失败：" + expressionVerifyResult.ErrorMessage);
				}
				break;
			}
			case VariableType.Mapping:
			{
				MappingVariableConfig mappingConfig = Config.Value.Deserialize<MappingVariableConfig>(VariableConsts.VariableConfigSerializerOptions);
				if (mappingConfig == null)
				{
					throw new ArgumentException("Config");
				}
				if (!string.IsNullOrWhiteSpace(mappingConfig.MappingVariable))
				{
					if (Name == mappingConfig.MappingVariable)
					{
						throw new ArgumentException("连接外部<" + mappingConfig.MappingVariable + ">不能关联自身");
					}
					VarTag varTag = existTags.FirstOrDefault((VarTag x) => x.Name == mappingConfig.MappingVariable);
					if (varTag == null)
					{
						throw new ArgumentException("连接外部<" + mappingConfig.MappingVariable + ">不存在");
					}
					if (varTag.Type != VariableType.IO)
					{
						throw new ArgumentException("连接外部<" + mappingConfig.MappingVariable + ">仅支持外部通道变量");
					}
					if (varTag.DataType != variableDataType)
					{
						throw new ArgumentException($"数据类型<{VariableDataTypeConverter.ToTypeString(variableDataType)}>和连接外部<{mappingConfig.MappingVariable}>的数据类型<{VariableDataTypeConverter.ToTypeString(varTag.DataType)}> 不一致");
					}
				}
				break;
			}
			case VariableType.System:
				break;
			}
		}
		catch (ArgumentException ex)
		{
			return CheckResult.Fail(text + "变量配置错误：" + ex.Message);
		}
		catch (Exception)
		{
			return CheckResult.Fail(text + "变量配置错误");
		}
		return CheckResult.Success();
	}

	private ExpressionParameter GetExpressionVerifyParameter(VarTag tag)
	{
		if (VariableDataType.Bool.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(bool?));
		}
		if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(decimal?));
		}
		if (VariableDataType.DateTimeTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(DateTime?));
		}
		if (VariableDataType.StringTypes.HasFlag(tag.DataType))
		{
			return new ExpressionParameter(tag.Name, typeof(string));
		}
		throw new NotSupportedException(tag.DataType.ToString());
	}
}
