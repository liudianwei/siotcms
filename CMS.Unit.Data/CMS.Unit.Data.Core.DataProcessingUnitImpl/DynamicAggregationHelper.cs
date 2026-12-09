using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Ao.Stock.Kata;
using Ao.Stock.Querying;
using CMS.DataPersistence;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.DataPipline.Models.Metadata;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Models.Enums;
using Collections.Pooled;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using Npgsql;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

internal static class DynamicAggregationHelper
{
	public static KataSQLQueryExecuter GetMySQLQuerytAdapter(MySQLMetadataInfo meta, ILogger logger)
	{
		return new KataSQLQueryExecuter(new MySqlConnection(meta.ConnectionString), new MySqlCompiler(), logger);
	}

	public static KataSQLQueryExecuter GetMariaDbQuerytAdapter(MariaDbMetadataInfo meta, ILogger logger)
	{
		return new KataSQLQueryExecuter(new MySqlConnection(meta.ConnectionString), new MySqlCompiler(), logger);
	}

	public static KataSQLQueryExecuter GetSqliteQuerytAdapter(SqliteMetadataInfo meta, ILogger logger)
	{
		return new KataSQLQueryExecuter(new SqliteConnection(meta.ConnectionString), new SqliteCompiler(), logger);
	}

	public static KataSQLQueryExecuter GetPostgresQuerytAdapter(PostgresMetadataInfo meta, ILogger logger)
	{
		return new KataSQLQueryExecuter(new NpgsqlConnection(meta.ConnectionString), new PostgresCompiler(), logger);
	}

	public static KataSQLQueryExecuter GetSqlServiceQuerytAdapter(SqlServerMetadataInfo meta, ILogger logger)
	{
		return new KataSQLQueryExecuter(new SqlConnection(meta.ConnectionString), new SqlServerCompiler(), logger);
	}

	public static IList<IDictionary<string, object?>> Query<TMetadataFieldInfo>(string tableName, List<MySQLMetadataFieldInfo> infos, List<DataAggregationConfigItem> items, List<DataPoolEffectItem>? effectItems, KataSQLQueryExecuter queryExecuter, string dbType, Func<Query, KataMetadataVisitor> visitorFactory, bool isLimitOfToday, ILogger logger) where TMetadataFieldInfo : SQLMetadataFieldInfo
	{
		return Query(tableName, infos, items, effectItems, queryExecuter, (MySQLMetadataFieldInfo x) => x.ColumnName, dbType, visitorFactory, isLimitOfToday, logger);
	}

	public static IList<IDictionary<string, object?>> Query<TMetadataFieldInfo>(string tableName, List<TMetadataFieldInfo> infos, List<DataAggregationConfigItem> items, List<DataPoolEffectItem>? effectItems, KataSQLQueryExecuter queryExecuter, string dbType, Func<Query, KataMetadataVisitor> visitorFactory, bool isLimitOfToday, ILogger logger) where TMetadataFieldInfo : SQLMetadataFieldInfo
	{
		return Query(tableName, infos, items, effectItems, queryExecuter, (TMetadataFieldInfo x) => x.ColumnName, dbType, visitorFactory, isLimitOfToday, logger);
	}

	public static IList<IDictionary<string, object?>> Query<TMetadataFieldInfo>(string tableName, List<TMetadataFieldInfo> infos, List<DataAggregationConfigItem> items, List<DataPoolEffectItem>? effectItems, KataSQLQueryExecuter queryExecuter, Func<TMetadataFieldInfo, string?> columnNameGetter, string dbType, Func<Query, KataMetadataVisitor> visitorFactory, bool isLimitOfToday, ILogger logger) where TMetadataFieldInfo : MetadataFieldBasicInfo
	{
		List<DataAggregationConfigItem> list = items.Where((DataAggregationConfigItem p) => p.GroupType == GroupType.分组).ToList();
		List<TMetadataFieldInfo> list2 = new List<TMetadataFieldInfo>();
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		List<IQueryMetadata> list3 = new List<IQueryMetadata>();
		List<IQueryMetadata> list4 = new List<IQueryMetadata>();
		foreach (DataAggregationConfigItem item in list)
		{
			TMetadataFieldInfo item2 = infos.First((TMetadataFieldInfo x) => x.Name == item.FieldName);
			list2.Add(item2);
			list3.Add(GetMetadata(item.HandleType, item.FieldName, dbType));
			list4.Add(new AliasMetadata(GetMetadata(item.HandleType, item.FieldName, dbType), item.Name));
		}
		if (list3.Count != 0)
		{
			multipleQueryMetadata.Add(new GroupMetadata(list3));
		}
		foreach (DataAggregationConfigItem item3 in items.Where((DataAggregationConfigItem p) => p.GroupType == GroupType.汇总).ToList())
		{
			list4.Add(new AliasMetadata(GetMetadata(item3.HandleType, item3.FieldName, dbType), item3.Name));
		}
		if (list4.Count != 0)
		{
			multipleQueryMetadata.Add(new SelectMetadata(list4));
		}
		Query query = new Query().From(tableName);
		KataMetadataVisitor kataMetadataVisitor = visitorFactory(query);
		if (effectItems != null && effectItems.Count != 0)
		{
			List<IQueryMetadata> list5 = new List<IQueryMetadata>();
			foreach (IDictionary<string, object> item4 in from x in effectItems
				select x.New into x
				where x != null
				select x)
			{
				List<IQueryMetadata> list6 = new List<IQueryMetadata>();
				foreach (TMetadataFieldInfo groupColumn in list2)
				{
					columnNameGetter(groupColumn);
					object obj = item4[columnNameGetter(groupColumn)];
					string fieldName = kataMetadataVisitor.MethodWrapper.WrapValue(obj);
					DataAggregationConfigItem dataAggregationConfigItem = items.FirstOrDefault((DataAggregationConfigItem x) => x.FieldName == groupColumn.Name);
					if (CanUseFunction(dataAggregationConfigItem.HandleType))
					{
						list6.Add(new BinaryMetadata(GetMetadata(dataAggregationConfigItem.HandleType, dataAggregationConfigItem.FieldName, dbType), ExpressionType.Equal, GetMetadata(dataAggregationConfigItem.HandleType, fieldName, dbType, quto: false, raw: true)));
					}
					else if (obj == null)
					{
						list6.Add(new RawMetadata(" " + kataMetadataVisitor.MethodWrapper.Quto(dataAggregationConfigItem.FieldName) + " IS NULL "));
					}
					else
					{
						list6.Add(new BinaryMetadata(RawOrValue(dataAggregationConfigItem.FieldName, quto: true, raw: false), ExpressionType.Equal, RawOrValue(fieldName, quto: false, raw: true)));
					}
				}
				if (list6.Count > 1)
				{
					IQueryMetadata queryMetadata = null;
					for (int num = 0; num < list6.Count; num++)
					{
						queryMetadata = ((queryMetadata != null) ? new BinaryMetadata(queryMetadata, ExpressionType.AndAlso, list6[num]) : list6[num]);
					}
					if (queryMetadata != null)
					{
						list5.Add(WrapperMetadata.Brackets(queryMetadata));
					}
				}
				else if (list6.Count == 1)
				{
					list5.Add(WrapperMetadata.Brackets(list6[0]));
				}
			}
			multipleQueryMetadata.Add(new FilterMetadata(list5));
		}
		if (isLimitOfToday)
		{
			DateTime date = DateTime.Now.Date;
			DateTime dateTime = date.AddDays(1.0);
			query = query.Where("记录时间", ">=", date).Where("记录时间", "<", dateTime);
		}
		kataMetadataVisitor.Visit(multipleQueryMetadata, kataMetadataVisitor.CreateContext(multipleQueryMetadata));
		PooledList<IDictionary<string, object>> pooledList = new PooledList<IDictionary<string, object>>(ClearMode.Auto);
		QueryExecuteContext queryExecuteContext = new QueryExecuteContext
		{
			SetName = tableName
		};
		queryExecuteContext.SetDataConverter(new MapsConverter(pooledList));
		string text = queryExecuter.Compiler.Compile(query).ToString();
		logger.LogInformation("Executing {sql}", text);
		queryExecuter.ExecuteAsync(query, queryExecuteContext).GetAwaiter().GetResult()
			.Dispose();
		return pooledList;
	}

	private static SqlType GetSqlType(string dbType)
	{
		if (KnowsDbCode.IsSqlite(dbType))
		{
			return SqlType.SQLite;
		}
		if (KnowsDbCode.IsMysql(dbType) || KnowsDbCode.IsMariaDB(dbType))
		{
			return SqlType.MySql;
		}
		if (KnowsDbCode.IsSqlServer(dbType))
		{
			return SqlType.SqlServer;
		}
		if (KnowsDbCode.IsPostgreSql(dbType))
		{
			return SqlType.PostgreSql;
		}
		return SqlType.MySql;
	}

	private static IQueryMetadata RawOrValue(object fieldName, bool quto, bool raw)
	{
		if (raw)
		{
			return new RawMetadata(fieldName.ToString());
		}
		return new ValueMetadata(fieldName, quto);
	}

	private static bool CanUseFunction(HandleType handleType)
	{
		if ((uint)(handleType - 1) <= 7u)
		{
			return true;
		}
		return false;
	}

	public static IQueryMetadata GetMetadata(HandleType type, object fieldName, string dbType, bool quto = true, bool raw = false)
	{
		if (fieldName is DateTime dateTime)
		{
			fieldName = dateTime.ToString("yyyy-MM-dd HH:mm:ss");
		}
		switch (type)
		{
		case HandleType.区间自定义分组:
			throw new NotSupportedException();
		case HandleType.区间自动分组:
			throw new NotSupportedException();
		case HandleType.去重计数:
			return new MethodMetadata("distinctcount", RawOrValue(fieldName, quto, raw));
		case HandleType.记录个数:
			return new MethodMetadata("count", RawOrValue(fieldName, quto, raw));
		case HandleType.最早时间:
		case HandleType.最小值:
		case HandleType.第一个值:
			return new MethodMetadata("min", RawOrValue(fieldName, quto, raw));
		case HandleType.最晚时间:
		case HandleType.最大值:
		case HandleType.最后一个值:
			return new MethodMetadata("max", RawOrValue(fieldName, quto, raw));
		case HandleType.相同值为一组:
			return RawOrValue(fieldName, quto, raw);
		case HandleType.按年:
		case HandleType.按季:
		case HandleType.按月:
		case HandleType.按周:
		case HandleType.按日:
		case HandleType.按时:
		case HandleType.按分:
		case HandleType.按秒:
		{
			string text = fieldName?.ToString() ?? "NULL";
			if (!quto && KnowsDbCode.IsPostgreSql(dbType))
			{
				text += "::timestamp";
			}
			return GetFormatString(type, text, dbType, quto);
		}
		case HandleType.求和:
			return new MethodMetadata("sum", RawOrValue(fieldName, quto, raw));
		case HandleType.求平均:
			return new MethodMetadata("avg", RawOrValue(fieldName, quto, raw));
		default:
			throw new NotSupportedException(type.ToString());
		}
	}

	private static IQueryMetadata GetFormatString(HandleType handleType, string fieldName, string dbType, bool quto)
	{
		ToRawMethod method = ToRawMethod.None;
		switch (handleType)
		{
		case HandleType.按年:
			method = ToRawMethod.Year;
			break;
		case HandleType.按季:
			method = ToRawMethod.Quarter;
			break;
		case HandleType.按月:
			method = ToRawMethod.Month;
			break;
		case HandleType.按周:
			method = ToRawMethod.Week;
			break;
		case HandleType.按日:
			method = ToRawMethod.Day;
			break;
		case HandleType.按时:
			method = ToRawMethod.Hour;
			break;
		case HandleType.按分:
			method = ToRawMethod.Minute;
			break;
		}
		return new RawMetadata(new MergeHelper(GetSqlType(dbType)).ToRaw(method, fieldName?.ToString() ?? string.Empty, quto));
	}
}
