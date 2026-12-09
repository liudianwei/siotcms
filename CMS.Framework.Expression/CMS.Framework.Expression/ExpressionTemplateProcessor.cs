using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DynamicExpresso;

namespace CMS.Framework.Expression;

public sealed class ExpressionTemplateProcessor : IDisposable
{
	private readonly Interpreter _interpreter;

	private static readonly Regex ExpressionPattern = new Regex("\\{\\{(.*?)\\}\\}", RegexOptions.Compiled);

	private readonly Dictionary<string, Lambda> _expressionCache = new Dictionary<string, Lambda>();

	private bool _disposed;

	public ExpressionTemplateProcessor()
	{
		_interpreter = new Interpreter();
		ExpressionTemplateFunctions.RegisterDefaultFunctions(_interpreter);
	}

	public string ProcessTemplate(string template, IDictionary<string, object> variables)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		if (variables == null)
		{
			throw new ArgumentNullException("variables");
		}
		if (string.IsNullOrEmpty(template))
		{
			return string.Empty;
		}
		foreach (KeyValuePair<string, object> variable in variables)
		{
			_interpreter.SetVariable(variable.Key, variable.Value);
		}
		StringBuilder stringBuilder = new StringBuilder(template.Length);
		int num = 0;
		foreach (Match item in ExpressionPattern.Matches(template))
		{
			stringBuilder.Append(template, num, item.Index - num);
			num = item.Index + item.Length;
			string expressionText = item.Groups[1].Value.Trim();
			string value = EvaluateExpression(expressionText);
			stringBuilder.Append(value);
		}
		if (num < template.Length)
		{
			stringBuilder.Append(template, num, template.Length - num);
		}
		return stringBuilder.ToString();
	}

	private string EvaluateExpression(string expressionText)
	{
		try
		{
			if (!_expressionCache.TryGetValue(expressionText, out Lambda value))
			{
				value = _interpreter.Parse(expressionText);
				_expressionCache[expressionText] = value;
			}
			return value.Invoke()?.ToString() ?? string.Empty;
		}
		catch (Exception ex)
		{
			return "Error: " + ex.Message;
		}
	}

	public IReadOnlyList<string> ProcessTemplatesBatch(IEnumerable<string> templates, IDictionary<string, object> variables)
	{
		if (templates == null)
		{
			throw new ArgumentNullException("templates");
		}
		if (variables == null)
		{
			throw new ArgumentNullException("variables");
		}
		List<string> results = new List<string>();
		object syncLock = new object();
		Parallel.ForEach(templates, (string template) =>
		{
			string item = ProcessTemplate(template, variables);
			lock (syncLock)
			{
				results.Add(item);
			}
		});
		return results;
	}

	public void RegisterFunction(string name, Delegate function)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("函数名称不能为空", "name");
		}
		if ((object)function == null)
		{
			throw new ArgumentNullException("function");
		}
		_interpreter.SetFunction(name, function);
		_expressionCache.Clear();
	}

	public void ClearCache()
	{
		_expressionCache.Clear();
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_expressionCache.Clear();
			_disposed = true;
		}
	}
}
