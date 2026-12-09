using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Services;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;
using NLog;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class FormulaCalculationUnit : DynamicExpressoDataProcessingUnit<FormulaCalculationUnitConfig>
{
	private readonly IExpressionExecutor _expressionExecutor;

	private new readonly Microsoft.Extensions.Logging.ILogger _logger;

	private readonly string[] _expressionVariables;

	protected override void Process(List<DataMessage> messages)
	{
		lock (_lastValueShareLocker)
		{
			string expression = string.Empty;
			messages.ForEach((DataMessage p) =>
			{
				Dictionary<string, object> flowDynamicParamMap = p.GetFlowDynamicParamMap();
				try
				{
					flowDynamicParamMap.ToList().ForEach((KeyValuePair<string, object> kv) =>
					{
						SetExpressionVariable(kv.Key, kv.Value);
					});
					string[] expressionVariables = _expressionVariables;
					foreach (string text in expressionVariables)
					{
						_lastFlowDynamicParamMap.TryGetValue(text, out object value);
						SetExpressionPreVariable(text, value);
					}
					expression = ReplaceExpression(Config.Expression);
					expression = ReplaceExpression_TrueFalse(expression);
					expression = ReplaceExpression_IF(expression);
					object value2 = _interpreter.Eval(expression);
					p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
					{
						Data = new Dictionary<string, object> { { Config.OutputFlowVariableName, value2 } }
					});
				}
				catch (Exception ex)
				{
					p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
					{
						Data = new Dictionary<string, object> { { Config.OutputFlowVariableName, null } }
					});
					p.UpdateProcessFlowInfo(this, expression + "：" + ex.Message);
					if (TryGetTableId(out string tableId))
					{
						using (ScopeContext.PushProperty("tableId", tableId))
						{
							_logger.LogWarning(ex, "Execute expression failed " + expression);
						}
					}
					else
					{
						_logger.LogWarning(ex, "Execute expression failed " + expression);
					}
				}
				Dictionary<string, object> flowDynamicParamMap2 = p.GetFlowDynamicParamMap();
				_lastFlowDynamicParamMap = flowDynamicParamMap2;
			});
		}
	}

	protected override void SetExpressionVariable(string name, object value)
	{
		if (value is bool flag)
		{
			base.SetExpressionVariable(name, flag ? 1 : 0);
		}
		else
		{
			base.SetExpressionVariable(name, value);
		}
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public FormulaCalculationUnit(FormulaCalculationUnitConfig config, DynamicExpressResultLastValueShareCache shareCache, ILogger<FormulaCalculationUnit> logger, IExpressionExecutor expressionExecutor)
		: base(config, shareCache, (ILogger<DynamicExpressoDataProcessingUnit<FormulaCalculationUnitConfig>>)logger)
	{
		_logger = logger;
		_expressionExecutor = expressionExecutor;
		_expressionVariables = _expressionExecutor.DetectVariables(config.Expression);
	}

	private string ReplaceExpression_TrueFalse(string expression)
	{
		expression = expression.Replace("true", "1");
		expression = expression.Replace("false", "0");
		return expression;
	}

	private string ReplaceExpression_IF(string expression)
	{
		if (string.IsNullOrEmpty(expression))
		{
			return expression;
		}
		StringBuilder stringBuilder = new StringBuilder(expression.Length);
		int num = 0;
		while (num < expression.Length)
		{
			char c = expression[num];
			int endIndex;
			string condition;
			string trueValue;
			string falseValue;
			if ((c == '"' || c == '\'') ? true : false)
			{
				num = AppendQuotedSegment(expression, num, stringBuilder);
			}
			else if (TryReadIfFunction(expression, num, out endIndex, out condition, out trueValue, out falseValue))
			{
				stringBuilder.Append("((").Append(ReplaceExpression_IF(condition.Trim())).Append(") ? (")
					.Append(ReplaceExpression_IF(trueValue.Trim()))
					.Append(") : (")
					.Append(ReplaceExpression_IF(falseValue.Trim()))
					.Append("))");
				num = endIndex + 1;
			}
			else
			{
				stringBuilder.Append(c);
				num++;
			}
		}
		return stringBuilder.ToString();
	}

	private static bool TryReadIfFunction(string expression, int index, out int endIndex, out string condition, out string trueValue, out string falseValue)
	{
		endIndex = -1;
		condition = string.Empty;
		trueValue = string.Empty;
		falseValue = string.Empty;
		if (!IsStandaloneIfFunction(expression, index))
		{
			return false;
		}
		int i;
		for (i = index + 2; i < expression.Length && char.IsWhiteSpace(expression[i]); i++)
		{
		}
		if (i >= expression.Length || expression[i] != '(')
		{
			return false;
		}
		if (!TryFindMatchingParenthesis(expression, i, out endIndex))
		{
			return false;
		}
		List<string> list = SplitTopLevelArguments(expression.Substring(i + 1, endIndex - i - 1));
		if (list.Count != 3)
		{
			return false;
		}
		condition = list[0];
		trueValue = list[1];
		falseValue = list[2];
		return true;
	}

	private static bool IsStandaloneIfFunction(string expression, int index)
	{
		if (index + 1 >= expression.Length || expression[index] != 'I' || expression[index + 1] != 'F')
		{
			return false;
		}
		if (index > 0 && (expression[index - 1] == '.' || IsIdentifierCharacter(expression[index - 1])))
		{
			return false;
		}
		int i;
		for (i = index + 2; i < expression.Length && char.IsWhiteSpace(expression[i]); i++)
		{
		}
		if (i < expression.Length)
		{
			return expression[i] == '(';
		}
		return false;
	}

	private static bool TryFindMatchingParenthesis(string expression, int openParenthesisIndex, out int closeParenthesisIndex)
	{
		closeParenthesisIndex = -1;
		int num = 0;
		for (int i = openParenthesisIndex; i < expression.Length; i++)
		{
			char c = expression[i];
			if ((c == '"' || c == '\'') ? true : false)
			{
				i = SkipQuotedSegment(expression, i) - 1;
				continue;
			}
			switch (c)
			{
			case '(':
				num++;
				break;
			case ')':
				num--;
				if (num == 0)
				{
					closeParenthesisIndex = i;
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static List<string> SplitTopLevelArguments(string argumentsText)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder(argumentsText.Length);
		int num = 0;
		for (int i = 0; i < argumentsText.Length; i++)
		{
			char c = argumentsText[i];
			if ((c == '"' || c == '\'') ? true : false)
			{
				i = AppendQuotedSegment(argumentsText, i, stringBuilder) - 1;
				continue;
			}
			if (c == '(')
			{
				num++;
			}
			else if (c == ')' && num > 0)
			{
				num--;
			}
			else if (c == ',' && num == 0)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				continue;
			}
			stringBuilder.Append(c);
		}
		list.Add(stringBuilder.ToString());
		return list;
	}

	private static int AppendQuotedSegment(string expression, int startIndex, StringBuilder result)
	{
		int num = SkipQuotedSegment(expression, startIndex);
		result.Append(expression, startIndex, num - startIndex);
		return num;
	}

	private static int SkipQuotedSegment(string expression, int startIndex)
	{
		char c = expression[startIndex];
		int num = startIndex + 1;
		while (num < expression.Length)
		{
			if (expression[num] == '\\' && num + 1 < expression.Length)
			{
				num += 2;
				continue;
			}
			if (expression[num] == c)
			{
				return num + 1;
			}
			num++;
		}
		return expression.Length;
	}

	private static bool IsIdentifierCharacter(char value)
	{
		if ((value == '@' || value == '_') ? true : false)
		{
			return true;
		}
		switch (char.GetUnicodeCategory(value))
		{
		case UnicodeCategory.UppercaseLetter:
		case UnicodeCategory.LowercaseLetter:
		case UnicodeCategory.TitlecaseLetter:
		case UnicodeCategory.ModifierLetter:
		case UnicodeCategory.OtherLetter:
		case UnicodeCategory.NonSpacingMark:
		case UnicodeCategory.SpacingCombiningMark:
		case UnicodeCategory.DecimalDigitNumber:
		case UnicodeCategory.LetterNumber:
		case UnicodeCategory.Format:
		case UnicodeCategory.ConnectorPunctuation:
			return true;
		default:
			return false;
		}
	}

	private bool TryGetTableId(out string? tableId)
	{
		tableId = null;
		if (!Config.LastValueShareKey.Contains('_'))
		{
			return false;
		}
		string text = Config.LastValueShareKey.Split('_')[0];
		if (Guid.TryParse(text, out var _))
		{
			tableId = text;
			return true;
		}
		return false;
	}
}
