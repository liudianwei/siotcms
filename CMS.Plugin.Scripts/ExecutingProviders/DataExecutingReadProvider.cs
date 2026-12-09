using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class DataExecutingReadProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity DataReadIdentity = new ScriptExecuteIdentity("CMS.Data", "read");

	public static readonly DataExecutingReadProvider Instance = new DataExecutingReadProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.Data.read");

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[1]
	{
		new ScriptMethodIdentity("数据管理", "查询数据", "List<Dictionary<string,string>> data=DataRead(\"数据表名\",\"1=1\",\"a desc\");", "查询数据管理中指定数据表，匹配条件的记录数据", "List<Dictionary<string,string>> 结果集", new Argument[3]
		{
			new Argument("tableName", "string", "数据表名字"),
			new Argument("where", "string", "查询的where条件"),
			new Argument("order", "string", "排序条件")
		}, "Dictionary<string, string>> DataRead(string tableName, string where,string orderby=null)")
	};

	public ScriptExecuteIdentity Identity => DataReadIdentity;

	public bool SendScripter => true;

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
		string tableName = inputs[0];
		FilingTable filingTable = (from x in requiredService2.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault();
		string text = ((filingTable == null) ? (from x in requiredService3.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault()?.Id.ToString() : filingTable.Id.ToString());
		if (text == null)
		{
			return Array.Empty<string>();
		}
		string value = inputs[1];
		string text2 = inputs[2];
		string input = requiredService.CreateConnectionString(GetDatabaseName(requiredService4));
		using DbConnection dbConnection = requiredService.CurrentIntangible.Get<DbConnection, string>(input);
		requiredService.CurrentIntangible.Get<SqlType, bool>(input: false);
		requiredService.CurrentIntangible.Get<TableHelper, bool>(input: false);
		IMethodWrapper methodWrapper = requiredService.CurrentIntangible.Get<IMethodWrapper, bool>(input: false);
		dbConnection.Open();
		string text3 = $"SELECT * FROM {methodWrapper.Quto(text)} {(string.IsNullOrEmpty(value) ? string.Empty : "WHERE")} {value}";
		if (!string.IsNullOrEmpty(text2))
		{
			text3 = text3 + " ORDER BY " + text2;
		}
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		using (DbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = text3;
			using DbDataReader dbDataReader = dbCommand.ExecuteReader();
			while (dbDataReader.Read())
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				for (int num = 0; num < dbDataReader.FieldCount; num++)
				{
					string name = dbDataReader.GetName(num);
					object obj = dbDataReader.GetValue(num);
					if (!name.StartsWith("__$"))
					{
						if (obj == DBNull.Value)
						{
							obj = null;
						}
						dictionary[name] = obj?.ToString();
					}
				}
				list.Add(dictionary);
			}
		}
		return new string[1] { JsonSerializer.Serialize(list) };
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
