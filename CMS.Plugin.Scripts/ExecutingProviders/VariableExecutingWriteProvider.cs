using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class VariableExecutingWriteProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity WriteIdentity = new ScriptExecuteIdentity("CMS.RuntimeVariable", "write");

	public static readonly VariableExecutingWriteProvider Instance = new VariableExecutingWriteProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.RuntimeVariable.write");

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[2]
	{
		new ScriptMethodIdentity("变量", "写入单个变量", "DataQuality? data=WriteVariable(\"a1\",\"1\");", "给指定单个变量设置指定的值", "DataQuality? 写后结果 public enum DataQuality\r\n{\r\n    NotInited = -1,\r\n    Good,\r\n    NotExist,\r\n    NotFormat,\r\n    DeviceDisconnect,\r\n    Other\r\n}", new Argument[2]
		{
			new Argument("name", "string", "变量名"),
			new Argument("value", "string", "变量值")
		}, "DataQuality? WriteVariable(string name, string value)"),
		new ScriptMethodIdentity("变量", "写入多个变量", "Dictionary<string,DataQuality> data=WriteVariables(new Dictionary<string,string>{[\"a1\"]=\"1\",[\"a2\"]=\"1\"});", "通过变量名称同时获取多个变量的值", "Dictionary<string,DataQuality> 写后结果字典 public enum DataQuality\r\n{\r\n    NotInited = -1,\r\n    Good,\r\n    NotExist,\r\n    NotFormat,\r\n    DeviceDisconnect,\r\n    Other\r\n}", new Argument[1]
		{
			new Argument("variables", "Dictionary<string,string>", "变量名值映射")
		}, "Dictionary<string, DataQuality> WriteVariables(System.Collections.Generic.Dictionary<string, string> variables)")
	};

	public ScriptExecuteIdentity Identity => WriteIdentity;

	public bool SendScripter => true;

	public IScriptExecutor CreateScriptExecutor(IServiceProvider provider)
	{
		return this;
	}

	public async Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs)
	{
		IVariableTypeDeterminer requiredService = provider.GetRequiredService<IVariableTypeDeterminer>();
		Dictionary<string, object> variables = JsonSerializer.Deserialize<Dictionary<string, object>>(inputs[0]);
		string text = JsonSerializer.Serialize((await requiredService.WriteVariableAsync(variables)).Content);
		return new string[1] { text };
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
