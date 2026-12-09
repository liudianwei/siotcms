using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Scripts.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class VariableExecutingReadProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity ReadIdentity = new ScriptExecuteIdentity("CMS.RuntimeVariable", "read");

	public static readonly VariableExecutingReadProvider Instance = new VariableExecutingReadProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.RuntimeVariable.read");

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[2]
	{
		new ScriptMethodIdentity("变量", "读取单个变量", "string data=ReadVariable(\"a1\");", "通过变量名称获取单个变量的值", "string 变量值字符串", new Argument[1]
		{
			new Argument("names", "string", "读取的变量名")
		}, "string ReadVariable(string name)"),
		new ScriptMethodIdentity("变量", "读取多个变量", "Dictionary<string,string> data=ReadVariables(\"a1\",\"a2\");", "通过变量名称同时获取多个变量的值", "Dictionary<string,string> 变量名和值字符串的字典", new Argument[1]
		{
			new Argument("names", "string[]", "读取的变量名数组")
		}, "Dictionary<string, string> ReadVariables(params string[] names)")
	};

	public ScriptExecuteIdentity Identity => ReadIdentity;

	public bool SendScripter => true;

	public IScriptExecutor CreateScriptExecutor(IServiceProvider provider)
	{
		return this;
	}

	public async Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs)
	{
		IVariableTypeDeterminer requiredService = provider.GetRequiredService<IVariableTypeDeterminer>();
		List<string> names = JsonSerializer.Deserialize<List<string>>(inputs[0]);
		string text = JsonSerializer.Serialize((await requiredService.ReadVariableAsync(names)).Content.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value?.Value?.ToString()));
		return new string[1] { text };
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
