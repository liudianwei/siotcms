using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class DataTableChangedProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity DataTableChangedIdentity = new ScriptExecuteIdentity("CMS.Data", "dataTableChanged");

	public static readonly DataTableChangedProvider Instance = new DataTableChangedProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.Data.dataTableChanged");

	public ScriptExecuteIdentity Identity => DataTableChangedIdentity;

	public bool SendScripter => true;

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[1]
	{
		new ScriptMethodIdentity("数据管理", "数据表变更", "DataTableChanged(\"数据表名\");", "通知数据表的数据发生变更", "bool 结果", new Argument[1]
		{
			new Argument("tableName", "string", "数据表名字")
		}, "bool DataTableChanged(string tableName)")
	};

	public IScriptExecutor CreateScriptExecutor(IServiceProvider provider)
	{
		return this;
	}

	public async Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs)
	{
		PubSubClient requiredService = provider.GetRequiredService<PubSubClient>();
		IFilingTableRepository requiredService2 = provider.GetRequiredService<IFilingTableRepository>();
		IAggregateTableRepository requiredService3 = provider.GetRequiredService<IAggregateTableRepository>();
		string tableName = inputs[0];
		FilingTable filingTable = (from x in requiredService2.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault();
		string text = ((filingTable == null) ? (from x in requiredService3.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault()?.Id.ToString() : filingTable.Id.ToString());
		if (text == null)
		{
			return new string[1] { bool.FalseString };
		}
		requiredService.Publish(new DataPipelineEvent(requiredService.GetTableChangedTopic(text), null));
		return new string[1] { bool.TrueString };
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
