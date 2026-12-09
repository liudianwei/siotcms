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
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Scripts.Abstractions;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Scripts.ExecutingProviders;

public class DataExecutingInsertProvider : IScriptAddition, IScriptExecutor, IScriptExecutorFactory
{
	public static readonly ScriptExecuteIdentity DataInsertIdentity = new ScriptExecuteIdentity("CMS.Data", "insert");

	public static readonly DataExecutingInsertProvider Instance = new DataExecutingInsertProvider();

	private static readonly string Code = ScriptLoader.Load("CMS.Data.insert");

	public IEnumerable<ScriptMethodIdentity> MethodIdentities => new ScriptMethodIdentity[1]
	{
		new ScriptMethodIdentity("数据管理", "插入数据", "DataInsert(\"数据表名\",new string[][]{new string[]{\"值1\",\"值2\"},new string[]{\"值1\",\"值2\"}});", "给数据管理中指定数据表插入n行记录数据", "int 影响行数", new Argument[2]
		{
			new Argument("tableName", "string", "数据表名字"),
			new Argument("datas", "string[][]", "数据行数据")
		}, "int DataInsert(string tableName, string[] datas)")
	};

	public ScriptExecuteIdentity Identity => DataInsertIdentity;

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
		IDataRuntimeConfig det = provider.GetRequiredService<IDataRuntimeConfig>();
		IFilingTableRepository requiredService = provider.GetRequiredService<IFilingTableRepository>();
		IAggregateTableRepository requiredService2 = provider.GetRequiredService<IAggregateTableRepository>();
		IProjectAccessor projectAccesstor = provider.GetRequiredService<IProjectAccessor>();
		ILogger<DataExecutingInsertProvider> logger = provider.GetRequiredService<ILogger<DataExecutingInsertProvider>>();
		PubSubClient pubSubClient = provider.GetRequiredService<PubSubClient>();
		string tableName = inputs[0];
		List<(string name, FieldType type)> names = new List<(string, FieldType)>();
		string id = null;
		FilingTable filingTable = (from x in requiredService.AsQueryable()
			where x.Name == tableName
			select x).FirstOrDefault();
		if (filingTable != null)
		{
			id = filingTable.Id.ToString();
			names = (from x in await requiredService.GetFilingTableFieldsAsync(filingTable.Id)
				orderby x.Sort
				select (FieldName: x.FieldName, FieldType: x.FieldType)).ToList();
		}
		else
		{
			AggregateTable aggregateTable = (from x in requiredService2.AsQueryable()
				where x.Name == tableName
				select x).FirstOrDefault();
			if (aggregateTable != null)
			{
				id = aggregateTable.Id.ToString();
				names = (from x in await requiredService2.GetAggregateTableFieldsAsync(aggregateTable.Id)
					orderby x.Sort
					select (FieldName: x.FieldName, FieldType: x.FieldType)).ToList();
			}
		}
		if (id == null)
		{
			return new string[1] { "0" };
		}
		string input = det.CreateConnectionString(GetDatabaseName(projectAccesstor));
		using DbConnection conn = det.CurrentIntangible.Get<DbConnection, string>(input);
		det.CurrentIntangible.Get<SqlType, bool>(input: false);
		det.CurrentIntangible.Get<TableHelper, bool>(input: false);
		IMethodWrapper methoWrapper = det.CurrentIntangible.Get<IMethodWrapper, bool>(input: false);
		conn.Open();
		IEnumerable<object> source = inputs.Skip(1).Select((string x, int i) => ChangeType(x, FieldDataTypeToType(names[i].type)));
		string text = $"INSERT INTO {methoWrapper.Quto(id)}({methoWrapper.Quto("记录时间")},{string.Join(",", names.Select(((string name, FieldType type) x) => methoWrapper.Quto(x.name)))}) VALUES('{DateTime.Now:yyyy-MM-dd HH:mm:ss}',{string.Join(",", source.Select((object x) => methoWrapper.WrapValue(x)))});";
		using DbCommand command = conn.CreateCommand();
		command.CommandText = text;
		logger.LogInformation("[Script] executing {sql}", text);
		int num = await command.ExecuteNonQueryAsync();
		if (num > 0)
		{
			pubSubClient.Publish(new DataPipelineEvent(pubSubClient.GetTableChangedTopic(id), null));
		}
		return new string[1] { num.ToString() };
	}

	protected virtual Func<string, Type> GetMigratorType(string id, List<(string name, FieldType type)> MetadataInfo)
	{
		Dictionary<string, Type> map = new Dictionary<string, Type>();
		map["_id"] = typeof(long);
		map["记录时间"] = typeof(DateTime);
		foreach (var item in MetadataInfo)
		{
			Type value = FieldDataTypeToType(item.type);
			map[item.name] = value;
		}
		return (string name) => map[name];
	}

	private Type? FieldDataTypeToType(FieldType type)
	{
		return type switch
		{
			FieldType.日期 => typeof(DateTime?), 
			FieldType.文本 => typeof(string), 
			FieldType.数值 => typeof(decimal?), 
			_ => null, 
		};
	}

	private object? ChangeType(object input, Type type)
	{
		if (input == null)
		{
			return null;
		}
		if (IsDateTime())
		{
			return ConvertDateTime();
		}
		if (input.GetType() == type)
		{
			return input;
		}
		if (type == typeof(string) && input is string)
		{
			return input;
		}
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			try
			{
				return ChangeType(input, type.GetGenericArguments()[0]);
			}
			catch (Exception)
			{
				return null;
			}
		}
		if (Convert.GetTypeCode(input) == TypeCode.Object && !(input is string))
		{
			return Convert.ChangeType(input?.ToString(), type);
		}
		return Convert.ChangeType(input, type);
		object? ConvertDateTime()
		{
			if (input is DateTime || input is DateTime?)
			{
				return new DateTime(((DateTime)input).Ticks / 10000000 * 10000000);
			}
			if (DateTime.TryParse(input.ToString(), out var result))
			{
				return new DateTime(result.Ticks / 10000000 * 10000000);
			}
			return null;
		}
		bool IsDateTime()
		{
			if (!(type == typeof(DateTime)))
			{
				return type == typeof(DateTime?);
			}
			return true;
		}
	}

	public string Modify(string script)
	{
		return script + "\n" + Code;
	}
}
