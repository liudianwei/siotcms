using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.SQL.Sqlkata;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using Collections.Pooled;
using Dapper;
using MediatR;
using Microsoft.Extensions.Logging;
using NLog;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public abstract class SQLDataPool<TDataPoolConfig, TMetadataInfo, TMetadataFieldInfo> : DataPoolBase<TDataPoolConfig>, IRunningControl where TDataPoolConfig : SQLDataPoolConfig<TMetadataInfo> where TMetadataInfo : SQLMetadataInfo<TMetadataFieldInfo> where TMetadataFieldInfo : SQLMetadataFieldInfo
{
	private enum OperatorTypes
	{
		Insert
	}

	private readonly struct ColumnsIdentity : IEquatable<ColumnsIdentity>
	{
		public string[] Columns { get; }

		public int Hash { get; }

		public ColumnsIdentity(string[] columns)
		{
			Columns = columns;
			HashCode hashCode = default;
			for (int k = 0; k < columns.Length; k++)
			{
				hashCode.Add(columns[k]);
			}
			Hash = hashCode.ToHashCode();
		}

		public override bool Equals([NotNullWhen(true)] object? obj)
		{
			if (obj is ColumnsIdentity other)
			{
				return Equals(other);
			}
			return false;
		}

		public bool Equals(SQLDataPool<TDataPoolConfig, TMetadataInfo, TMetadataFieldInfo>.ColumnsIdentity other)
		{
			if (other.Hash == Hash)
			{
				if (Columns.Length == other.Columns.Length)
				{
					return Enumerable.SequenceEqual(Columns, other.Columns);
				}
				return false;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Hash;
		}
	}

	private class OperatorData
	{
		public OperatorTypes Type { get; }

		public ColumnsIdentity Columns { get; }

		public object?[] Values { get; }

		public OperatorData(OperatorTypes type, ColumnsIdentity columns, object?[] values)
		{
			Type = type;
			Columns = columns;
			Values = values;
		}
	}

	private class OperatorPressedData
	{
		public object?[] Datas { get; }

		public OperatorPressedData(object?[] datas)
		{
			Datas = datas;
		}
	}

	private class SQLTabelInfo : IDisposable
	{
		private readonly CancellationTokenSource tokenSource = new CancellationTokenSource();

		private readonly TaskCompletionSource completionSource = new TaskCompletionSource();

		public DbConnection Connection;

		public string TableName;

		public Compiler Compiler;

		public Func<string, Type> TypeFetcher;

		private readonly object locker = new object();

		private List<DataMessage> allMessages = new List<DataMessage>();

		private Dictionary<ColumnsIdentity, List<OperatorPressedData>> OperatorDatas = new Dictionary<ColumnsIdentity, List<OperatorPressedData>>();

		public Microsoft.Extensions.Logging.ILogger? Logger;

		private KataSQLOperationAdapter adapter;

		public PubSubClient PubSubClient;

		public IMediator Mediator { get; set; }

		public Task LoopTask => completionSource.Task;

		public string Id { get; set; }

		public DateTime? LastExecuteTime { get; set; }

		public IDataDebugConfig DataDebugConfig { get; set; }

		public void Start()
		{
			adapter = new KataSQLOperationAdapter(Connection, TableName, Compiler);
			Task.Factory.StartNew((Func<object?, Task>)LoopInsert, (object?)this, TaskCreationOptions.LongRunning);
		}

		public async Task ExecuteNowAsync()
		{
			(Dictionary<ColumnsIdentity, List<OperatorPressedData>>, List<DataMessage>) coll = GetCollections();
			if (coll.Item1.Count != 0)
			{
				foreach (KeyValuePair<ColumnsIdentity, List<OperatorPressedData>> item in coll.Item1)
				{
					try
					{
						await InsertAsync(item);
						PubSubClient.Publish(new DataPipelineEvent(PubSubClient.GetTableChangedTopic(Id), coll.Item2));
					}
					catch (Exception ex)
					{
						if (Mediator != null && (DataDebugConfig?.Enabled ?? false))
						{
							await Mediator.Send(new DataDebugAddListRequest(new DataDebugCreateDto
							{
								RecordTime = DateTime.Now,
								TableId = DataDebugConfig.TableId,
								TableName = DataDebugConfig.TableName,
								Info = ex.Message
							}));
						}
						throw;
					}
				}
			}
			if (coll.Item2.Count != 0)
			{
				PubSubClient.Publish(new DataPipelineEvent(PubSubClient.GetTableCompleteTopic(Id), coll.Item2));
			}
		}

		private async Task InsertAsync(KeyValuePair<ColumnsIdentity, List<OperatorPressedData>> item)
		{
			if (!(adapter.Compiler is SqlServerCompiler))
			{
				await adapter.InsertAsync(item.Key.Columns, item.Value.Select((OperatorPressedData x) => x.Datas));
				return;
			}
			List<object?[]> list = new List<object[]>();
			int num = 0;
			foreach (OperatorPressedData v in item.Value)
			{
				if (num + v.Datas.Length > 2100)
				{
					await adapter.InsertAsync(item.Key.Columns, list);
					list.Clear();
					num = 0;
				}
				list.Add(v.Datas);
				num += v.Datas.Length;
			}
			if (list.Count != 0)
			{
				await adapter.InsertAsync(item.Key.Columns, list);
			}
		}

		private async Task LoopInsert(object? state)
		{
			SQLTabelInfo info = (SQLTabelInfo)state;
			try
			{
				while (!info.tokenSource.IsCancellationRequested)
				{
					try
					{
						await ExecuteNowAsync();
					}
					catch (Exception ex)
					{
						if (!(ex is OperationCanceledException))
						{
							Logger?.LogWarning(ex.ToString());
						}
					}
					finally
					{
						await Task.Delay(10000);
					}
				}
				await ExecuteNowAsync();
			}
			finally
			{
				info.Connection?.Dispose();
				completionSource.SetResult();
			}
		}

		public void Add(OperatorData data)
		{
			lock (locker)
			{
				if (!OperatorDatas.TryGetValue(data.Columns, out List<OperatorPressedData> value))
				{
					value = new List<OperatorPressedData>();
					OperatorDatas.Add(data.Columns, value);
				}
				value.Add(new OperatorPressedData(data.Values));
			}
		}

		public void AddMessage(List<DataMessage> messages)
		{
			lock (locker)
			{
				allMessages.AddRange(messages);
			}
		}

		public void AddMessage(DataMessage message)
		{
			lock (locker)
			{
				allMessages.Add(message);
			}
		}

		public (Dictionary<ColumnsIdentity, List<OperatorPressedData>>, List<DataMessage>) GetCollections()
		{
			List<DataMessage> item;
			Dictionary<ColumnsIdentity, List<OperatorPressedData>> operatorDatas;
			lock (locker)
			{
				item = allMessages;
				operatorDatas = OperatorDatas;
				allMessages = new List<DataMessage>();
				OperatorDatas = new Dictionary<ColumnsIdentity, List<OperatorPressedData>>();
			}
			return (operatorDatas, item);
		}

		private void Close()
		{
			tokenSource.Cancel();
		}

		public void Dispose()
		{
			Close();
			GC.SuppressFinalize(this);
		}
	}

	private ConcurrentDictionary<string, SQLTabelInfo> tableModelMap = new ConcurrentDictionary<string, SQLTabelInfo>();

	private PubSubClient _pubSubClient;

	private DateTime startTime;

	protected readonly Microsoft.Extensions.Logging.ILogger _logger;

	private readonly bool isSqlite;

	private readonly IFilingTableRepository filingTableRepository;

	private readonly HashSet<string> businessTableIds = new HashSet<string>();

	private readonly IMediator _mediator;

	protected override void Process(List<DataMessage> messages)
	{
		List<string> keys = Config.DataAggregationConfigItems?.Where((DataAggregationConfigItem x) => x.GroupType == GroupType.分组).Select((DataAggregationConfigItem x) => x.Name).ToList();
		bool flag = Config.DataAggregationConfigItems == null || Config.DataAggregationConfigItems.Count == 0;
		List<DataPoolEffectItem> list = new List<DataPoolEffectItem>();
		foreach (DataMessage message in messages)
		{
			DataMessage msg = message;
			Dictionary<string, List<IDictionary<string, object>>> dictionary = new Dictionary<string, List<IDictionary<string, object>>>();
			foreach (IGrouping<string, TMetadataFieldInfo> item in from fieldInfo in GetMetadataFieldInfos(Config.MetadataInfo)
				group fieldInfo by GetTableName(fieldInfo) into result
				select (result))
			{
				PooledDictionary<string, object> pooledDictionary = new PooledDictionary<string, object>(ClearMode.Auto);
				foreach (TMetadataFieldInfo item2 in item)
				{
					object value = GetValue(item2.Name);
					pooledDictionary[GetColumnName(item2)] = value;
				}
				if (!dictionary.TryGetValue(item.Key, out var value2))
				{
					value2 = new List<IDictionary<string, object>>();
					dictionary[item.Key] = value2;
				}
				pooledDictionary.Add("记录时间", GetValue("记录时间"));
				if (businessTableIds.Contains(item.Key))
				{
					pooledDictionary.Add("更新时间", GetValue("更新时间"));
				}
				value2.Add(pooledDictionary);
			}
			foreach (KeyValuePair<string, List<IDictionary<string, object>>> item3 in dictionary)
			{
				if (!tableModelMap.ContainsKey(item3.Key))
				{
					Func<string, Type> migratorType = GetMigratorType(item3.Key, GetMetadataInfo(Config));
					if (migratorType == null)
					{
						tableModelMap[item3.Key] = new SQLTabelInfo();
						_logger.LogWarning("GetMigratorTypeAsync({0}) fail return null", item3.Key);
						continue;
					}
					DbConnection dbConnection = GetDbConnection();
					SQLTabelInfo sQLTabelInfo = new SQLTabelInfo
					{
						Connection = dbConnection,
						TypeFetcher = migratorType,
						TableName = item3.Key,
						Compiler = GetCompiler(),
						Logger = _logger,
						PubSubClient = _pubSubClient,
						Id = Config.MetadataBasicInfo.ID,
						DataDebugConfig = Config,
						Mediator = _mediator
					};
					tableModelMap[item3.Key] = sQLTabelInfo;
					sQLTabelInfo.Start();
				}
			}
			foreach (KeyValuePair<string, List<IDictionary<string, object>>> item4 in dictionary)
			{
				SQLTabelInfo info = tableModelMap[item4.Key];
				if (info.Connection == null)
				{
					_logger.LogWarning("Skip({0}) with {1}", item4.Key, JsonSerializer.Serialize(item4));
					continue;
				}
				_logger.LogTrace("数据库连接状态是{0}", info.Connection.State);
				if (info.Connection.State == ConnectionState.Closed || info.Connection.State == ConnectionState.Broken)
				{
					if (!ReopenConnection(info.Connection, item4))
					{
						continue;
					}
				}
				else if (info.LastExecuteTime.HasValue && (DateTime.Now - info.LastExecuteTime.Value).TotalSeconds > 14400.0)
				{
					try
					{
						_logger.LogTrace("通过执行SQL检查数据库连接状态");
						info.Connection.Execute("SELECT 1");
					}
					catch (Exception exception)
					{
						_logger.LogWarning(exception, "数据库连接状态异常，尝试重新打开");
						if (!ReopenConnection(info.Connection, item4))
						{
							continue;
						}
					}
				}
				info.LastExecuteTime = DateTime.Now;
				List<IDictionary<string, object>> list2 = new List<IDictionary<string, object>>();
				List<IDictionary<string, object>> list3 = new List<IDictionary<string, object>>();
				foreach (IDictionary<string, object> item5 in item4.Value)
				{
					try
					{
						IEnumerable<object> enumerable = item5.Select((KeyValuePair<string, object> x) =>
						{
							Type type = info.TypeFetcher(x.Key);
							object value4 = x.Value;
							return (value4 == null) ? null : ChangeType(value4, type);
						});
						List<IDictionary<string, object>> collection = ColumnRowsHelper.CastToMap(item5.Keys, new IEnumerable<object>[1] { enumerable });
						if (flag)
						{
							list2.AddRange(collection);
						}
						else
						{
							list3.AddRange(collection);
						}
					}
					catch (Exception ex)
					{
						_logger.LogError(ex.ToString());
					}
				}
				try
				{
					if (list2.Count != 0)
					{
						foreach (IDictionary<string, object> item6 in list2)
						{
							info.Add(new OperatorData(OperatorTypes.Insert, new ColumnsIdentity(item6.Keys.ToArray()), item6.Values.ToArray()));
						}
						List<DataPoolEffectItem> value3 = list2.Select((IDictionary<string, object> x) => new DataPoolEffectItem
						{
							New = x
						}).ToList();
						DataMessage dataMessage = new DataMessage(Config)
						{
							ID = Guid.NewGuid().ToString("N")
						};
						dataMessage.AddProcessFlowInfo(this);
						dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
						{
							Data = new Dictionary<string, object>
							{
								{
									"IsDataAggregationDataKey",
									Config.DataAggregationConfigItems != null
								},
								{ "DataPoolEffectItem", value3 }
							}
						});
						info.AddMessage(dataMessage);
					}
					if (list3.Count != 0)
					{
						KataSQLOperationAdapter kataSQLOperationAdapter = new KataSQLOperationAdapter(info.Connection, info.TableName, info.Compiler);
						string[] ignoreComparer = new string[3] { "_id", "记录时间", "更新时间" };
						List<UpdateResult> source = kataSQLOperationAdapter.Update(keys, list3, new UpdateOptions
						{
							AddOrUpdate = true,
							KeyColumns = new string[1] { "_id" },
							IgnoreUpdates = new string[1] { "_id" },
							IgnoreComparer = ignoreComparer
						});
						list.AddRange(source.Select((UpdateResult x) => new DataPoolEffectItem
						{
							New = x.Datas
						}));
						_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(Config.MetadataBasicInfo.ID), null));
					}
				}
				catch (Exception ex2)
				{
					_logger.LogError(ex2.ToString());
				}
			}
			object? GetValue(string key)
			{
				foreach (ProcessFlowInfo processFlowInfo in msg.ProcessFlowInfos)
				{
					if (processFlowInfo.Payload != null && processFlowInfo.Payload.Data.TryGetValue(key, out object value4) && value4 != null)
					{
						return value4;
					}
				}
				return null;
			}
		}
		if (list.Count != 0)
		{
			DataMessage dataMessage2 = new DataMessage(Config)
			{
				ID = Guid.NewGuid().ToString("N")
			};
			dataMessage2.AddProcessFlowInfo(this);
			dataMessage2.UpdateProcessFlowInfo(this, new ProcessFlowPayload
			{
				Data = new Dictionary<string, object>
				{
					{
						"IsDataAggregationDataKey",
						Config.DataAggregationConfigItems != null
					},
					{ "DataPoolEffectItem", list }
				}
			});
			messages.Clear();
			messages.Add(dataMessage2);
		}
		else
		{
			messages.Clear();
		}
	}

	private bool ReopenConnection(DbConnection connection, KeyValuePair<string, List<IDictionary<string, object?>>> item)
	{
		try
		{
			connection.Open();
			return true;
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "重新打开数据库连接失败，Skip({0}) with {1}", item.Key, JsonSerializer.Serialize(item));
			return false;
		}
	}

	protected abstract DbConnection GetDbConnection();

	protected abstract Compiler GetCompiler();

	protected virtual Func<string, Type> GetMigratorType(string id, TMetadataInfo MetadataInfo)
	{
		Dictionary<string, Type> map = new Dictionary<string, Type>();
		map["_id"] = typeof(long);
		map["记录时间"] = typeof(DateTime);
		foreach (TMetadataFieldInfo metadataFieldInfo in MetadataInfo.MetadataFieldInfos)
		{
			Type value = FieldDataTypeToType(metadataFieldInfo.Type);
			map[metadataFieldInfo.ColumnName] = value;
		}
		return (string name) => map[name];
	}

	private Type? FieldDataTypeToType(FieldDataType type)
	{
		return type switch
		{
			FieldDataType.DateTime => typeof(DateTime?), 
			FieldDataType.Text => typeof(string), 
			FieldDataType.Numeric => typeof(decimal?), 
			FieldDataType.Boolean => typeof(bool?), 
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
			if (isSqlite)
			{
				if (input is DateTime)
				{
					return ((DateTime)input).ToString("yyyy-MM-dd HH:mm:ss");
				}
				return input.ToString();
			}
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
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "Raw data{input} to type{type}", input, type);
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

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public void Start()
	{
		startTime = DateTime.Now;
		foreach (Guid item in (from x in filingTableRepository.AsQueryable()
			where (int)x.TableType == 1
			select x.Id).ToList())
		{
			businessTableIds.Add(item.ToString());
		}
	}

	public void Stop()
	{
		try
		{
			foreach (KeyValuePair<string, SQLTabelInfo> item in tableModelMap)
			{
				item.Value.ExecuteNowAsync().GetAwaiter().GetResult();
				item.Value.Dispose();
			}
			tableModelMap.Clear();
			startTime = DateTime.Now;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex.ToString());
		}
	}

	public SQLDataPool(TDataPoolConfig config, ILogger<SQLDataPool<TDataPoolConfig, TMetadataInfo, TMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, (ILogger<DataPoolBase<TDataPoolConfig>>)logger)
	{
		_pubSubClient = pubSubClient;
		_logger = logger;
		isSqlite = GetType() == typeof(SqliteDataPool);
		this.filingTableRepository = filingTableRepository;
		_mediator = mediator;
	}

	protected virtual TMetadataInfo GetMetadataInfo(TDataPoolConfig config)
	{
		return config.MetadataInfo;
	}

	protected virtual IEnumerable<TMetadataFieldInfo> GetMetadataFieldInfos(TMetadataInfo metadataInfo)
	{
		return metadataInfo.MetadataFieldInfos;
	}

	protected virtual string? GetTableName(TMetadataFieldInfo fieldInfo)
	{
		return fieldInfo?.TableName;
	}

	protected virtual string? GetColumnName(TMetadataFieldInfo fieldInfo)
	{
		return fieldInfo?.ColumnName;
	}

	public override void Handle(List<DataMessage> messages)
	{
		using (ScopeContext.PushProperty("tableId", Config.MetadataInfo.ID))
		{
			base.Handle(messages);
		}
	}
}
