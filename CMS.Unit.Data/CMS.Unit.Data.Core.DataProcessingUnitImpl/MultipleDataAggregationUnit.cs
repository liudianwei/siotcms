using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Ao.Stock.Kata;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;
using Microsoft.Extensions.Logging;
using NLog;
using SqlKata;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataProcessingUnitImpl;

public class MultipleDataAggregationUnit : DataProcessingUnitBase<MultipleDataAggregationUnitConfig>
{
	private bool first = true;

	private readonly object locker = new object();

	private DateTime lastInvoke = DateTime.Now;

	private readonly IDataRuntimeConfig dataCfg;

	private readonly ILogger<MultipleDataAggregationUnit> logger;

	private readonly IFilingTableRepository filingTableRepository;

	private readonly PubSubClient _pubSubClient;

	private static int ExecuteNonQuery(DbConnection connection, string sql, DbTransaction? transaction)
	{
		using DbCommand dbCommand = connection.CreateCommand(sql);
		dbCommand.Transaction = transaction;
		dbCommand.CommandTimeout = 1800;
		return dbCommand.ExecuteNonQuery();
	}

	private static ToRawMethod ToRaw(HandleType handleType)
	{
		switch (handleType)
		{
		case HandleType.按年:
			return ToRawMethod.Year;
		case HandleType.按季:
			return ToRawMethod.Quarter;
		case HandleType.按月:
			return ToRawMethod.Month;
		case HandleType.按周:
			return ToRawMethod.Week;
		case HandleType.按日:
			return ToRawMethod.Day;
		case HandleType.按时:
			return ToRawMethod.Hour;
		case HandleType.按分:
			return ToRawMethod.Minute;
		case HandleType.按秒:
			return ToRawMethod.Second;
		case HandleType.相同值为一组:
			return ToRawMethod.None;
		case HandleType.去重计数:
			return ToRawMethod.DistinctCount;
		case HandleType.记录个数:
			return ToRawMethod.Count;
		case HandleType.最早时间:
		case HandleType.最小值:
		case HandleType.第一个值:
			return ToRawMethod.Min;
		case HandleType.最晚时间:
		case HandleType.最大值:
		case HandleType.最后一个值:
			return ToRawMethod.Max;
		case HandleType.求和:
			return ToRawMethod.Sum;
		case HandleType.求平均:
			return ToRawMethod.Avg;
		default:
			throw new NotSupportedException(handleType.ToString());
		}
	}

	protected override void Process(List<DataMessage> messages)
	{
		using (ScopeContext.PushProperty("tableId", Config.AggregationTable))
		{
			DataMessage dataMessage = messages[0];
			try
			{
				List<DataPoolEffectItem> list = (messages[0].GetFlowDynamicParamMap().TryGetValue("DataPoolEffectItem", out object value) ? ((List<DataPoolEffectItem>)value) : null);
				if (list == null)
				{
					messages.Clear();
					Compiler compiler = dataCfg.Get<Compiler>();
					bool flag = Config.DataAggregationConfigItems.Any((DataAggregationConfigItem x) => x.GroupType == GroupType.分组);
					if (!flag)
					{
						using DbConnection connection = dataCfg.GetDbConnection(Config.DatabaseName);
						string text = compiler.Compile(new Query().From(Config.AggregationTable).AsDelete()).ToString();
						ValueStopwatch valueStopwatch = ValueStopwatch.StartNew();
						int result = connection.ExecuteNonQueryAsync(text, null, 300).GetAwaiter().GetResult();
						logger.LogInformation("Executing sql {sql} \n effect {count} took {time}ms", text, result, valueStopwatch.GetElapsedTime().TotalMilliseconds);
					}
					dataCfg.GetMethodTranslator();
					dataCfg.GetMethodWrapper();
					ISQLMetadataInfoWithFields source = (ISQLMetadataInfoWithFields)Config.MetadataInfo;
					MergeHelper mergeHelper = DataVocationalHelper.GetMergeHelper(dataCfg.EngineCode);
					mergeHelper.UseDerivedExists = Config.DataAggregationConfigItems.Where((DataAggregationConfigItem x) => x.GroupType == GroupType.分组).All((DataAggregationConfigItem x) => x.HandleType == HandleType.相同值为一组);
					SourceTableColumnBuilder sourceTableColumnBuilder = new SourceTableColumnBuilder(mergeHelper, "a", "b");
					(from x in filingTableRepository.AsQueryable()
						where ((object)x.Id).ToString() == source.MetadataFieldInfos[0].TableName && (int)x.TableType == 1
						select x).Any();
					List<SourceTableColumnDefine> list2 = new List<SourceTableColumnDefine>();
					list2.Add(sourceTableColumnBuilder.DateTime("记录时间", "记录时间", ToRawMethod.Now, isGroup: false, onlySet: true).AllNotNull());
					SqlType sqlType = dataCfg.CurrentIntangible.Get<SqlType, bool>(input: false);
					ExpressionReplement expressionReplement = ExpressionReplement.Create(sqlType);
					MergeHelper mergeHelper2 = new MergeHelper(sqlType);
					List<SourceTableColumnDefine> list3 = new List<SourceTableColumnDefine>();
					List<SourceTableColumnDefine> list4 = new List<SourceTableColumnDefine>();
					foreach (DataAggregationConfigItem dataAggregationConfigItem in Config.DataAggregationConfigItems)
					{
						ToRawMethod method = DataVocationalHelper.Convert(dataAggregationConfigItem.HandleType);
						bool isGroup = dataAggregationConfigItem.GroupType == GroupType.分组;
						SourceTableColumnDefine sourceTableColumnDefine = null;
						bool ok;
						if ("记录时间" == dataAggregationConfigItem.FieldName)
						{
							switch (dataAggregationConfigItem.HandleType)
							{
							case HandleType.按年:
							case HandleType.按季:
							case HandleType.按月:
							case HandleType.按周:
							case HandleType.按日:
							case HandleType.按时:
							case HandleType.按分:
							case HandleType.按秒:
								dataAggregationConfigItem.Formula = mergeHelper2.Wrap(DefaultDateTimePartNames.GetField(ToRaw(dataAggregationConfigItem.HandleType), dataAggregationConfigItem.FieldName, out ok));
								break;
							case HandleType.最早时间:
							case HandleType.第一个值:
								dataAggregationConfigItem.Formula = mergeHelper2.ToRaw(ToRawMethod.Min, mergeHelper2.Wrap("a") + "." + mergeHelper2.Wrap(DefaultDateTimePartNames.GetField(ToRaw(dataAggregationConfigItem.HandleType), dataAggregationConfigItem.FieldName, out ok)), quto: false);
								break;
							case HandleType.最晚时间:
							case HandleType.最后一个值:
								dataAggregationConfigItem.Formula = mergeHelper2.ToRaw(ToRawMethod.Max, mergeHelper2.Wrap("a") + "." + mergeHelper2.Wrap(DefaultDateTimePartNames.GetField(ToRaw(dataAggregationConfigItem.HandleType), dataAggregationConfigItem.FieldName, out ok)), quto: false);
								break;
							default:
								dataAggregationConfigItem.Formula = mergeHelper2.ToRaw(ToRaw(dataAggregationConfigItem.HandleType), expressionReplement.FunctionMapper.Now(), quto: false);
								break;
							}
						}
						if (!string.IsNullOrWhiteSpace(dataAggregationConfigItem.Formula))
						{
							sourceTableColumnDefine = sourceTableColumnBuilder.MethodRaw(dataAggregationConfigItem.Name, dataAggregationConfigItem.Formula, dataAggregationConfigItem.FieldName, isGroup);
							sourceTableColumnDefine.Raw = dataAggregationConfigItem.Formula;
							if ("记录时间" != dataAggregationConfigItem.FieldName)
							{
								list3.Add(sourceTableColumnDefine);
							}
							else
							{
								string field = DefaultDateTimePartNames.GetField(ToRaw(dataAggregationConfigItem.HandleType), sourceTableColumnDefine.DestColumn.Field, out ok);
								sourceTableColumnDefine.DestColumn.RawFormat = string.Format(string.IsNullOrEmpty(sourceTableColumnBuilder.DestAlias) ? string.Empty : (mergeHelper2.Wrap("{0}") + "." + mergeHelper2.Wrap(field)), sourceTableColumnBuilder.DestAlias);
								sourceTableColumnDefine.DestColumn.Raw = sourceTableColumnDefine.DestColumn.RawFormat;
								switch (dataAggregationConfigItem.HandleType)
								{
								case HandleType.按年:
									sourceTableColumnDefine.Method = ToRawMethod.Year;
									break;
								case HandleType.按季:
									sourceTableColumnDefine.Method = ToRawMethod.Quarter;
									break;
								case HandleType.按月:
									sourceTableColumnDefine.Method = ToRawMethod.Month;
									break;
								case HandleType.按周:
									sourceTableColumnDefine.Method = ToRawMethod.Week;
									break;
								case HandleType.按日:
									sourceTableColumnDefine.Method = ToRawMethod.Day;
									break;
								case HandleType.按时:
									sourceTableColumnDefine.Method = ToRawMethod.Hour;
									break;
								case HandleType.按分:
									sourceTableColumnDefine.Method = ToRawMethod.Minute;
									break;
								case HandleType.按秒:
									sourceTableColumnDefine.Method = ToRawMethod.Second;
									break;
								}
								list4.Add(sourceTableColumnDefine);
							}
						}
						else
						{
							sourceTableColumnDefine = sourceTableColumnBuilder.Method(dataAggregationConfigItem.FieldName, dataAggregationConfigItem.Name, method, isGroup);
							list4.Add(sourceTableColumnDefine);
						}
						sourceTableColumnDefine.ExpandDateTime = dataAggregationConfigItem.FieldType == FieldType.日期;
						sourceTableColumnDefine.DestColumn.ExpandDateTime = sourceTableColumnDefine.ExpandDateTime;
						list2.Add(sourceTableColumnDefine);
					}
					expressionReplement.SetColumns(list4);
					expressionReplement.ReplaceFormual(list3);
					SourceTableDefine sourceTableDefine = new SourceTableDefine(source.MetadataFieldInfos[0].TableName, list2);
					using DbConnection dbConnection = dataCfg.GetDbConnection(Config.DatabaseName);
					dbConnection.Open();
					using DbTransaction dbTransaction = dbConnection.BeginTransaction();
					string text2 = null;
					string text3 = null;
					try
					{
						string text4 = Config.AggregationTable + "_effect";
						CompileOptions options = CompileOptions.EffectJoin(text4);
						text2 = mergeHelper.CompileInsert(Config.AggregationTable, sourceTableDefine, options);
						text3 = mergeHelper.CompileUpdate(Config.AggregationTable, sourceTableDefine, options);
						ValueStopwatch valueStopwatch2 = ValueStopwatch.StartNew();
						int num = ExecuteNonQuery(dbConnection, text2, dbTransaction);
						logger.LogInformation("Executing sql {sql} \n effect {count} took {time}ms", text2, num, valueStopwatch2.GetElapsedTime().TotalMilliseconds);
						if (flag)
						{
							valueStopwatch2 = ValueStopwatch.StartNew();
							num = ExecuteNonQuery(dbConnection, text3, dbTransaction);
							logger.LogInformation("Executing sql {sql} \n effect {count} took {time}ms", text3, num, valueStopwatch2.GetElapsedTime().TotalMilliseconds);
						}
						string text5 = TruncateHelper.Sql(text4, sqlType);
						valueStopwatch2 = ValueStopwatch.StartNew();
						num = ExecuteNonQuery(dbConnection, text5, dbTransaction);
						logger.LogInformation("Trucate sql {sql} \n effect {count} took {time}ms", text5, num, valueStopwatch2.GetElapsedTime().TotalMilliseconds);
						dbTransaction.Commit();
						_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(Config.AggregationTable), null));
						return;
					}
					catch (Exception ex)
					{
						logger.LogError("Fail to execute \n{0}\n{1}", text2, text3);
						logger.LogError(ex.ToString());
						messages.Add(dataMessage.Copy(this, ex.Message));
						return;
					}
				}
				bool isLimitOfToday = false;
				if (0 == 0)
				{
					Dictionary<string, object> dictionary = messages.FirstOrDefault()?.GetFlowDynamicParamMap();
					if (dictionary != null && dictionary.TryGetValue("IsDataAggregationDataKey", out var value2))
					{
						isLimitOfToday = value2 is bool flag2 && !flag2;
					}
				}
				ProcessFlowInfo? processFlowInfo = dataMessage.ProcessFlowInfos.FirstOrDefault((ProcessFlowInfo x) => x.Payload != null && x.Payload.Data.ContainsKey("_id")) ?? throw new KeyNotFoundException("_id not found in \n" + dataMessage.ToJsonString());
				DateTime now = DateTime.Now;
				object obj = processFlowInfo.Payload.Data["记录时间"];
				if (list == null && (DateTime?)obj < lastInvoke)
				{
					messages.ForEach((DataMessage p) =>
					{
						p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
						{
							Data = new Dictionary<string, object>()
						}, isBreak: true);
					});
					return;
				}
				lastInvoke = now;
				IList<IDictionary<string, object?>> list5 = Query(list, isLimitOfToday);
				messages.Clear();
				string text6 = dataMessage.ToJsonString();
				foreach (IDictionary<string, object> item in list5)
				{
					DataMessage dataMessage2 = text6.FromJsonString<DataMessage>();
					ProcessFlowInfo? processFlowInfo2 = dataMessage2.ProcessFlowInfos.FirstOrDefault((ProcessFlowInfo x) => x.Payload != null && x.Payload.Data.ContainsKey("_id")) ?? throw new KeyNotFoundException("_id not found in \n" + text6);
					now = DateTime.Now;
					processFlowInfo2.Payload.Data["_id"] = now.Ticks;
					processFlowInfo2.Payload.Data["记录时间"] = now;
					processFlowInfo2.Payload.Data["更新时间"] = now;
					dataMessage2.AddProcessFlowInfo(this);
					dataMessage2.UpdateProcessFlowInfo(this, new ProcessFlowPayload
					{
						Data = item
					});
					messages.Add(dataMessage2);
				}
			}
			catch (Exception ex2)
			{
				logger.LogError(ex2.ToString());
				messages.Add(dataMessage.Copy(this, ex2.Message));
			}
		}
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public MultipleDataAggregationUnit(MultipleDataAggregationUnitConfig config, IDataRuntimeConfig dataCfg, ILogger<MultipleDataAggregationUnit> logger, IFilingTableRepository filingTableRepository, PubSubClient pubSubClient)
		: base(config, (ILogger<DataProcessingUnitBase<MultipleDataAggregationUnitConfig>>)logger)
	{
		this.dataCfg = dataCfg;
		this.logger = logger;
		this.filingTableRepository = filingTableRepository;
		_pubSubClient = pubSubClient;
	}

	private KataSQLQueryExecuter GetQuerytAdapter()
	{
		if (Config.MetadataInfo is MySQLMetadataInfo meta)
		{
			return DynamicAggregationHelper.GetMySQLQuerytAdapter(meta, logger);
		}
		if (Config.MetadataInfo is SqlServerMetadataInfo meta2)
		{
			return DynamicAggregationHelper.GetSqlServiceQuerytAdapter(meta2, logger);
		}
		if (Config.MetadataInfo is MariaDbMetadataInfo meta3)
		{
			return DynamicAggregationHelper.GetMariaDbQuerytAdapter(meta3, logger);
		}
		if (Config.MetadataInfo is SqliteMetadataInfo meta4)
		{
			return DynamicAggregationHelper.GetSqliteQuerytAdapter(meta4, logger);
		}
		if (Config.MetadataInfo is PostgresMetadataInfo meta5)
		{
			return DynamicAggregationHelper.GetPostgresQuerytAdapter(meta5, logger);
		}
		throw new NotSupportedException(Config.MetadataInfo.GetType().FullName);
	}

	private IList<IDictionary<string, object?>> Query(List<DataPoolEffectItem>? dataPoolEffectItems, bool isLimitOfToday)
	{
		if (Config.MetadataInfo is MySQLMetadataInfo mySQLMetadataInfo)
		{
			string tableName = mySQLMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName, mySQLMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter, "mysql", (Query q) => KataMetadataVisitor.Mysql(q), isLimitOfToday, logger);
		}
		if (Config.MetadataInfo is SqlServerMetadataInfo sqlServerMetadataInfo)
		{
			string tableName2 = sqlServerMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter2 = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName2, sqlServerMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter2, "sqlserver", (Query q) => KataMetadataVisitor.SqlServer(q), isLimitOfToday, logger);
		}
		if (Config.MetadataInfo is MariaDbMetadataInfo mariaDbMetadataInfo)
		{
			string tableName3 = mariaDbMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter3 = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName3, mariaDbMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter3, "mysql", (Query q) => KataMetadataVisitor.Mysql(q), isLimitOfToday, logger);
		}
		if (Config.MetadataInfo is SqliteMetadataInfo sqliteMetadataInfo)
		{
			string tableName4 = sqliteMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter4 = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName4, sqliteMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter4, "sqlite", (Query q) => KataMetadataVisitor.Sqlite(q), isLimitOfToday, logger);
		}
		if (Config.MetadataInfo is PostgresMetadataInfo postgresMetadataInfo)
		{
			string tableName5 = postgresMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter5 = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName5, postgresMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter5, "postgresql", (Query q) => KataMetadataVisitor.PostgrSql(q), isLimitOfToday, logger);
		}
		if (Config.MetadataInfo is OracleMetadataInfo oracleMetadataInfo)
		{
			string tableName6 = oracleMetadataInfo.MetadataFieldInfos[0].TableName;
			using KataSQLQueryExecuter queryExecuter6 = GetQuerytAdapter();
			return DynamicAggregationHelper.Query(tableName6, oracleMetadataInfo.MetadataFieldInfos, Config.DataAggregationConfigItems, dataPoolEffectItems, queryExecuter6, "oracle", (Query q) =>
			{
				KataMetadataVisitor kataMetadataVisitor = KataMetadataVisitor.PostgrSql(q);
				return new KataMetadataVisitor(new OracleCompiler(), q, kataMetadataVisitor.Translator, kataMetadataVisitor.MethodWrapper);
			}, isLimitOfToday, logger);
		}
		throw new NotSupportedException(Config.MetadataInfo.GetType().FullName);
	}
}
