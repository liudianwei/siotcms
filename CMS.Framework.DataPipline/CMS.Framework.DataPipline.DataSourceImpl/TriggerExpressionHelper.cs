using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class TriggerExpressionHelper
{
	public static string[] GetOperator()
	{
		return new string[21]
		{
			"+", "-", "*", "/", "%", ">", ">=", "<", "<=", "==",
			"!=", "&&", "||", "!", "(", ")", ",", ".", "?", ":",
			".Value"
		}.OrderByDescending((string x) => x.Length).ToArray();
	}

	public static string[] GetFunctions()
	{
		return new string[47]
		{
			"BRACKET", "DATE", "DATEDIF", "DAY", "DAYS", "YEAR", "HOUR", "MINUTE", "MONTH", "SECOND",
			"NETWORKDAYS", "NOW", "TODAY", "WEEKDAY", "WEEKNUM", "WORKDAY", "IF", "TRUE", "FALSE", "AND",
			"OR", "NOT", "ABS", "RAND", "RANDBETWEEN", "ROUND", "ROUNDDOWN", "ROUNDUP", "SUM", "COUNT",
			"COUNTA", "AVERAGE", "MAX", "MIN", "MEDIAN", "CHAR", "CONCATENATE", "LEFT", "LEN", "LOWER",
			"MID", "REPLACE", "RIGHT", "TEXT", "TODATE", "TRIM", "UPPER"
		}.OrderByDescending((string x) => x.Length).ToArray();
	}

	public static string[] GetTagsFromExpression(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return Array.Empty<string>();
		}
		List<string> list = expression.Split(GetOperator(), StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
		list.RemoveAll((string p) =>
		{
			string text = p.ToLower();
			long result;
			return text == "true" || text == "false" || long.TryParse(p, out result);
		});
		string[] functions = GetFunctions();
		list.RemoveAll((string p) => functions.Contains(p, StringComparer.OrdinalIgnoreCase));
		list.RemoveAll((string p) => Regex.IsMatch(p, "^[\"'].*[\"']$"));
		return list.Distinct().ToArray();
	}

	public static string ReplaceVariables(string formula, string oldVar, string newVar)
	{
		if (string.IsNullOrEmpty(formula) || string.IsNullOrWhiteSpace(formula))
		{
			return formula;
		}
		if (string.IsNullOrWhiteSpace(oldVar))
		{
			throw new ArgumentException("oldVar不能为 null 或空白。", "oldVar");
		}
		if (string.IsNullOrWhiteSpace(newVar))
		{
			throw new ArgumentException("newVar不能为 null 或空白。", "newVar");
		}
		string pattern = $"(?<![\"'`])(?:\\b|\\.)({Regex.Escape(oldVar)})\\b(?![\"'`])|(?<=[\"'])({Regex.Escape(oldVar)})(?=[\"'])";
		formula = Regex.Replace(formula, pattern, newVar);
		return formula;
	}

	public static bool ContainsVariable(string formula, string varName)
	{
		if (string.IsNullOrWhiteSpace(formula))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(varName))
		{
			return false;
		}
		string pattern = "(?<!['\".\\w])" + EscapeSpecialCharacters(varName) + "(?![\\w.])";
		return Regex.IsMatch(formula, pattern);
	}

	private static string EscapeSpecialCharacters(string input)
	{
		List<string> list = new List<string>();
		string text = input;
		foreach (string item in list)
		{
			if (text.Contains(item))
			{
				text = text.Replace(item, "\\" + item);
			}
		}
		return text;
	}
}
