using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class DataExecutingCleanProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity DataCleanIdentity = new ScriptExecuteIdentity("CMS.Data", "clean");

	public static readonly DataExecutingCleanProvider Instance = new DataExecutingCleanProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.Data.clean");

	public ScriptExecuteIdentity Identity => DataCleanIdentity;

	public bool SendScripter => true;

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[1]
	{
		new ScriptMethodIdentity("数据管理", "清除数据", "DataClean(\"数据表名\");", "清除数据管理中指定数据表的所有记录数据", "int 影响行数", new Argument[1]
		{
			new Argument("tableName", "string", "数据表名字")
		}, "int DataClean(string tableName)")
	};

	public IScriptExecutor CreateScriptExecutor(IServiceProvider provider)
	{
		return this;
	}

	private string GetDatabaseName(IProjectAccessor accessor)
	{
		return (accessor.GetProjectAsync().GetAwaiter().GetResult() ?? throw new Exception("Project not found")).Info.Id + "_data";
	}

	public async Task<string[]> ExecuteAsync(IServiceProvider provider, string[] inputs)
	{
		IDataRuntimeConfig requiredService = provider.GetRequiredService<IDataRuntimeConfig>();
		IFilingTableRepository requiredService2 = provider.GetRequiredService<IFilingTableRepository>();
		IAggregateTableRepository requiredService3 = provider.GetRequiredService<IAggregateTableRepository>();
		IProjectAccessor requiredService4 = provider.GetRequiredService<IProjectAccessor>();
		PubSubClient pubSubClient = provider.GetRequiredService<PubSubClient>();
		string tableName = inputs[0];
		FilingTable filingTable = (from x in requiredService2.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault();
		string id = ((filingTable == null) ? (from x in requiredService3.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault()?.Id.ToString() : filingTable.Id.ToString());
		if (id == null)
		{
			return new string[1] { "0" };
		}
		string input = requiredService.CreateConnectionString(GetDatabaseName(requiredService4));
		using DbConnection conn = requiredService.CurrentIntangible.Get<DbConnection, string>(input);
		requiredService.CurrentIntangible.Get<SqlType, bool>(input: false);
		requiredService.CurrentIntangible.Get<TableHelper, bool>(input: false);
		IMethodWrapper methodWrapper = requiredService.CurrentIntangible.Get<IMethodWrapper, bool>(input: false);
		conn.Open();
		string commandText = "DELETE FROM " + methodWrapper.Quto(id);
		using DbCommand command = conn.CreateCommand();
		command.CommandText = commandText;
		int num = await command.ExecuteNonQueryAsync();
		if (num > 0)
		{
			pubSubClient.Publish(new DataPipelineEvent(pubSubClient.GetTableChangedTopic(id), null));
		}
		return new string[1] { num.ToString() };
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
