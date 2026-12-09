using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.SqlGen;

namespace FastBIRe;

public class MigrationService : DbMigration
{
	public const string DefaultInsertQueryViewFormat = "vq_{0}_insert";

	public const string DefaultUpdateQueryViewFormat = "vq_{0}_update";

	public const string AutoTimeTriggerPrefx = "AGT_";

	public const string AutoGenIndexPrefx = "IXAG_";

	public const string AutoGenForceIndexPrefx = "IXFG_";

	public const string DefaultEffectSuffix = "_effect";

	private string effectSuffix = "_effect";

	public string EffectSuffix
	{
		get
		{
			return effectSuffix;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException("The EffectSuffix can't be null or empty");
			}
			effectSuffix = value;
		}
	}

	public bool EffectMode { get; set; }

	public bool EffectTrigger { get; set; }

	public bool ImmediatelyAggregate { get; set; }

	public IReadOnlyList<string>? NotRemoveColumns { get; set; } = new string[2] { "_id", "记录时间" };

	public Func<string, string> IdColumnFetcher { get; set; } = (string s) => "_id";

	public bool ViewMode { get; set; }

	public string InsertQueryViewFormat { get; set; } = "vq_{0}_insert";

	public string UpdateQueryViewFormat { get; set; } = "vq_{0}_update";

	public MigrationService(DbConnection connection)
		: base(connection)
	{
	}

	public MigrationService(DbConnection connection, string database)
		: base(connection, database)
	{
	}

	public string CreateTable(string table)
	{
		IMigrationGenerator migrationGenerator = DdlGeneratorFactory.MigrationGenerator();
		DatabaseTable databaseTable = new DatabaseTable
		{
			Name = table
		};
		databaseTable.AddColumn("_id", DbType.Int64, (DatabaseColumn x) =>
		{
			x.AddIdentity().AddPrimaryKey("PK_" + table + "_id");
		});
		databaseTable.AddColumn("记录时间", DbType.DateTime, (DatabaseColumn x) =>
		{
			x.Nullable = false;
			x.AddIndex("IDX_" + table + "_记录时间");
		});
		return migrationGenerator.AddTable(databaseTable);
	}

	public async Task<int> SyncIndexAutoAsync(string tableName, IEnumerable<TableColumnDefine> columns, string? idxName = null, string? refTable = null, Action<SyncIndexOptions>? optionDec = null, CancellationToken token = default(CancellationToken))
	{
		string tableEncod = MD5Helper.ComputeHash(refTable ?? tableName);
		int num = await IndexByteLenHelper.GetIndexByteLenAsync(Connection, SqlType, CommandTimeout);
		if (idxName == null)
		{
			idxName = "IXAG_" + tableEncod;
		}
		int num2 = 0;
		DatabaseTable table = Reader.Table(tableName);
		List<string> needDrops = (from x in table.Indexes
			where x.Name.StartsWith("IXAG_" + tableEncod)
			select x.Name).ToList();
		if (table != null)
		{
			int num3 = columns.Sum((TableColumnDefine x) => x.Length);
			List<string> columns2 = columns.Select((TableColumnDefine x) => x.Field).ToList();
			if (num3 > num)
			{
				List<string> createdIdxs = new List<string>();
				int num4 = num2;
				num2 = num4 + await SyncIndexSingleAsync(tableName, columns2, createdIdxs, optionDec, refTable ?? tableName, token);
				foreach (string item2 in createdIdxs)
				{
					needDrops.Remove(item2);
				}
			}
			else
			{
				needDrops.Remove(idxName);
				int num4 = num2;
				num2 = num4 + await SyncIndexAsync(tableName, columns2, idxName, optionDec, refTable ?? tableName, token);
			}
		}
		if (needDrops.Count != 0)
		{
			table = Reader.Table(tableName);
			foreach (string item in needDrops)
			{
				if (table.Indexes.Any((DatabaseIndex x) => x.Name == item))
				{
					string sql = TableHelper.DropIndex(item, tableName);
					int num4 = num2;
					num2 = num4 + await ExecuteNonQueryAsync(sql, token);
				}
			}
		}
		return num2;
	}

	public async Task<int> SyncIndexAutoAsync(string destTable, SourceTableDefine tableDef, string? sourceIdxName = null, string? destIdxName = null, Action<SyncIndexOptions>? optionDec = null, CancellationToken token = default(CancellationToken))
	{
		if (sourceIdxName == null)
		{
			sourceIdxName = "IXAG_" + MD5Helper.ComputeHash(destTable);
		}
		if (destIdxName == null)
		{
			destIdxName = sourceIdxName + "_g";
		}
		List<SourceTableColumnDefine> groupColumns = new List<SourceTableColumnDefine>();
		MergeHelper mergeHelper = GetMergeHelper();
		foreach (SourceTableColumnDefine column in tableDef.Columns)
		{
			if (!column.IsGroup)
			{
				continue;
			}
			if (column.ExpandDateTime)
			{
				SourceTableColumnDefine sourceTableColumnDefine = column.Copy();
				string field = DefaultDateTimePartNames.GetField(sourceTableColumnDefine.Method, sourceTableColumnDefine.Field, out var ok);
				if (ok)
				{
					sourceTableColumnDefine.Field = field;
					string raw = (sourceTableColumnDefine.RawFormat = mergeHelper.Wrap(sourceTableColumnDefine.Field));
					sourceTableColumnDefine.Raw = raw;
				}
				groupColumns.Add(sourceTableColumnDefine);
			}
			else
			{
				groupColumns.Add(column);
			}
		}
		return await SyncIndexAutoAsync(tableDef.Table, groupColumns, sourceIdxName, destTable, optionDec, token) + await SyncIndexAutoAsync(destTable, groupColumns.Select((SourceTableColumnDefine x) => x.DestColumn), destIdxName, destTable, optionDec, token);
	}

	public Task<int> SyncIndexSingleAsync(string table, IEnumerable<string> columns, List<string>? outIndexNames = null, Action<SyncIndexOptions>? optionDec = null, string? refTable = null, CancellationToken token = default(CancellationToken))
	{
		SyncIndexOptions syncIndexOptions = new SyncIndexOptions
		{
			Table = table,
			Columns = columns,
			IndexNameCreator = (string s) => "IXAG_" + MD5Helper.ComputeHash(refTable ?? table) + "_" + s
		};
		optionDec?.Invoke(syncIndexOptions);
		return SyncIndexSingleAsync(syncIndexOptions, outIndexNames, token);
	}

	public Task<int> SyncIndexAsync(string table, IEnumerable<string> columns, string? idxName = null, Action<SyncIndexOptions>? optionDec = null, string? refTable = null, CancellationToken token = default(CancellationToken))
	{
		SyncIndexOptions syncIndexOptions = new SyncIndexOptions
		{
			Table = table,
			Columns = columns,
			IndexName = idxName,
			IndexNameCreator = (string s) => "IXAG_" + MD5Helper.ComputeHash(refTable ?? table) + "_" + s
		};
		optionDec?.Invoke(syncIndexOptions);
		return SyncIndexAsync(syncIndexOptions, token);
	}

	public List<string> RunMigration(string table, IReadOnlyList<TableColumnDefine> news, IEnumerable<TableColumnDefine> oldRefs)
	{
		List<string> list = new List<string>();
		List<string> list2 = RunMigration(list, table, news, oldRefs);
		list2.AddRange(list);
		return list2;
	}

	public virtual IReadOnlyList<KeyValuePair<string, ToRawMethod>> AddDateTimePartColumns(DatabaseTable table, string field)
	{
		string dataType = GetColumnBuilder().Type(DbType.DateTime);
		IReadOnlyList<KeyValuePair<string, ToRawMethod>> datePartNames = DefaultDateTimePartNames.GetDatePartNames(field);
		List<KeyValuePair<string, ToRawMethod>> list = new List<KeyValuePair<string, ToRawMethod>>();
		foreach (KeyValuePair<string, ToRawMethod> item in datePartNames)
		{
			if (!table.Columns.Any((DatabaseColumn x) => x.Name == item.Key))
			{
				table.AddColumn(item.Key, dataType, (DatabaseColumn x) =>
				{
					x.Nullable = true;
				});
				list.Add(item);
			}
		}
		return list;
	}

	public static string MakeForceIndexName(string table, IEnumerable<string> columns, IEnumerable<bool> orders)
	{
		string value = MD5Helper.ComputeHash(table);
		string value2 = MD5Helper.ComputeHash(string.Join("_", columns.Concat(orders.Select((bool x) => (!x) ? "0" : "1"))));
		return $"{"IXFG_"}_{value}_{value2}";
	}

	public List<string> RunMigration(List<string> scripts, string table, IReadOnlyList<TableColumnDefine> news, IEnumerable<TableColumnDefine> oldRefs)
	{
		List<TableColumnDefine> groupNews = (from x in news
			group x by x.Field into x
			select x.First()).ToList();
		var renames = groupNews.Join(oldRefs, (TableColumnDefine x) => x.Id, (TableColumnDefine x) => x.Id, (TableColumnDefine x, TableColumnDefine y) => new
		{
			Old = y,
			New = x,
			IsRename = (x.Field != y.Field)
		});
		IMigrationGenerator migGen = DdlGeneratorFactory.MigrationGenerator();
		DatabaseTable databaseTable = Reader.Table(table);
		MergeHelper helper = GetMergeHelper();
		List<string> scriptBefore = new List<string>();
		HashSet<string> dropedIndexs = new HashSet<string>();
		List<string> second = CompareWithModify(table, (DatabaseTable x) =>
		{
			PrepareTable(x);
			List<TableColumnDefine> olds = (from tableColumnDefine in x.Columns.Select((DatabaseColumn databaseColumn2) =>
				{
					TableColumnDefine tableColumnDefine = news.FirstOrDefault((TableColumnDefine y) => y.Field == databaseColumn2.Name);
					if (tableColumnDefine != null)
					{
						databaseColumn2.Tag = true;
						databaseColumn2.Length = tableColumnDefine.Length;
						databaseColumn2.Nullable = tableColumnDefine.Nullable;
						databaseColumn2.DefaultValue = tableColumnDefine.DefaultValue;
					}
					TableColumnDefine tableColumnDefine2 = oldRefs.FirstOrDefault((TableColumnDefine y) => y.Field == databaseColumn2.Name);
					if (tableColumnDefine2 != null)
					{
						tableColumnDefine2.Type = databaseColumn2.DbDataType;
						return tableColumnDefine2;
					}
					return (TableColumnDefine)null;
				})
				where tableColumnDefine != null
				select tableColumnDefine).ToList();
			HashSet<string> hashSet = new HashSet<string>(from databaseColumn2 in x.Columns
				where databaseColumn2.Name.StartsWith("__$")
				select databaseColumn2.Name);
			foreach (TableColumnDefine item3 in news)
			{
				if (item3.ExpandDateTime)
				{
					foreach (KeyValuePair<string, ToRawMethod> datePartName in DefaultDateTimePartNames.GetDatePartNames(item3.Field))
					{
						hashSet.Remove(datePartName.Key);
					}
					IReadOnlyList<KeyValuePair<string, ToRawMethod>> readOnlyList = AddDateTimePartColumns(x, item3.Field);
					if (SqlType != SqlType.SQLite)
					{
						foreach (KeyValuePair<string, ToRawMethod> item4 in readOnlyList)
						{
							scripts.Add($"UPDATE {helper.Wrap(x.Name)} SET {helper.Wrap(item4.Key)} = {helper.ToRaw(item4.Value, item3.Field, quto: true)};");
						}
					}
				}
			}
			if (hashSet.Count != 0)
			{
				foreach (string item in hashSet)
				{
					x.Columns.RemoveAll((DatabaseColumn databaseColumn2) => databaseColumn2.Name == item);
				}
			}
			new HashSet<string>(x.Indexes.Select((DatabaseIndex databaseIndex) => databaseIndex.Name));
			foreach (var item5 in renames)
			{
				DatabaseColumn databaseColumn = x.FindColumn(item5.Old.Field);
				if (databaseColumn != null && databaseColumn.Name != item5.New.Field)
				{
					databaseColumn.Name = item5.New.Field;
					string item2 = migGen.RenameColumn(x, databaseColumn, item5.Old.Field);
					scriptBefore.Add(item2);
					databaseColumn.Name = item5.Old.Field;
				}
			}
			List<string> list2 = new List<string>();
			foreach (TableColumnDefine item6 in groupNews)
			{
				if (!string.IsNullOrEmpty(item6.Type))
				{
					DatabaseColumn col = x.FindColumn(item6.Field);
					if (col != null)
					{
						if (col.DbDataType.StartsWith("VARCHAR ", StringComparison.OrdinalIgnoreCase))
						{
							col.DbDataType = col.DbDataType.Remove(7, 1);
						}
						string text = col.DbDataType;
						string text2 = item6.Type;
						if (SqlType == SqlType.PostgreSql)
						{
							text = text.ToLower().Replace("decimal", "numeric");
							text2 = text2.ToLower().Replace("decimal", "numeric");
						}
						if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
						{
							col.DbDataType = item6.Type;
							if (col.IsIndexed)
							{
								list2.AddRange(from y in x.Indexes
									where y.Columns.Any((DatabaseColumn q) => q.Name == col.Name)
									select y.Name);
							}
						}
					}
				}
			}
			List<TableColumnDefine> list3 = groupNews.Where((TableColumnDefine n) => !olds.Any((TableColumnDefine y) => y.Id == n.Id)).ToList();
			HashSet<string> rms = new HashSet<string>(from databaseColumn2 in x.Columns
				where !databaseColumn2.Name.StartsWith("__$") && databaseColumn2.Tag == null && (NotRemoveColumns == null || !NotRemoveColumns.Contains(databaseColumn2.Name))
				select databaseColumn2.Name into text3
				where !news.Any((TableColumnDefine y) => y.Field == text3)
				where !renames.Any(y => y.IsRename && y.Old.Field == text3)
				select text3);
			x.Columns.RemoveAll((DatabaseColumn databaseColumn2) => rms.Contains(databaseColumn2.Name));
			foreach (TableColumnDefine col2 in list3)
			{
				x.AddColumn(col2.Field, col2.Type, (DatabaseColumn databaseColumn2) =>
				{
					databaseColumn2.Nullable = col2.Nullable;
					databaseColumn2.DefaultValue = col2.DefaultValue;
					databaseColumn2.Length = col2.Length;
				});
			}
			HashSet<string> hashSet2 = new HashSet<string>((from y in x.Indexes
				where y.Name.StartsWith("IXFG_")
				select y.Name).Except(list2));
			foreach (IGrouping<string, TableColumnDefine> item7 in from tableColumnDefine in news
				where !string.IsNullOrEmpty(tableColumnDefine.IndexGroup)
				group tableColumnDefine by tableColumnDefine.IndexGroup)
			{
				string[] array = (from y in item7
					orderby y.IndexOrder
					select y.Field).ToArray();
				string idxName = MakeForceIndexName(x.Name, array, from tableColumnDefine in item7
					orderby tableColumnDefine.IndexOrder
					select tableColumnDefine.Desc);
				if (!x.Indexes.Any((DatabaseIndex y) => y.Name == idxName))
				{
					scripts.Add(TableHelper.CreateIndex(idxName, table, array, (from y in item7
						orderby y.IndexOrder
						select y.Desc).ToArray(), item7.Any((TableColumnDefine tableColumnDefine) => tableColumnDefine.IndexUnique)));
				}
				hashSet2.Remove(idxName);
			}
			if (hashSet2.Count != 0)
			{
				foreach (string item8 in hashSet2)
				{
					if (dropedIndexs.Add(item8))
					{
						scripts.Add(TableHelper.DropIndex(item8, x.Name));
					}
				}
			}
		}).Execute();
		second = scriptBefore.Concat(second).ToList();
		string key = "AGT_" + table;
		second.AddRange(from x in databaseTable.Triggers
			where x.Name.StartsWith(key)
			select ComputeTriggerHelper.Instance.DropRaw(x.Name, x.TableName, SqlType));
		second.AddRange(from x in databaseTable.Triggers
			where x.Name.StartsWith("trigger_")
			select ComputeTriggerHelper.Instance.DropRaw(x.Name, x.TableName, SqlType));
		List<TableColumnDefine> list = news.Where((TableColumnDefine x) => x.ExpandDateTime).ToList();
		if (list.Count != 0)
		{
			IEnumerable<string> collection = CreateExpandTriggerSql(key, table, helper, list);
			second.AddRange(collection);
		}
		return second;
	}

	private IEnumerable<string> CreateExpandTriggerSql(string key, string table, MergeHelper helper, IEnumerable<TableColumnDefine> columnDefines)
	{
		List<TriggerField> list = new List<TriggerField>();
		foreach (TableColumnDefine columnDefine in columnDefines)
		{
			foreach (KeyValuePair<string, ToRawMethod> datePartName in DefaultDateTimePartNames.GetDatePartNames(columnDefine.Field))
			{
				list.Add(new TriggerField(datePartName.Key, helper.ToRaw(datePartName.Value, ((SqlType == SqlType.SqlServer) ? string.Empty : "NEW.") + helper.Wrap(columnDefine.Field), quto: false), columnDefine.Field, columnDefine.Type, columnDefine.RawFormat));
			}
		}
		string idColumn = IdColumnFetcher(table);
		return ComputeTriggerHelper.Instance.Create(key, table, list, idColumn, SqlType);
	}

	private bool IsTimePart(ToRawMethod method)
	{
		if ((uint)(method - 7) <= 7u)
		{
			return true;
		}
		return false;
	}

	public List<string> RunMigration(string destTable, SourceTableDefine tableDef, IEnumerable<TableColumnDefine> oldRefs, bool syncSource)
	{
		IReadOnlyList<SourceTableColumnDefine> columns = tableDef.Columns;
		_ = tableDef.Table;
		List<string> list = new List<string>();
		IMigrationGenerator migrationGenerator = DdlGeneratorFactory.MigrationGenerator();
		List<string> list2 = new List<string>();
		if (syncSource)
		{
			list2 = RunMigration(list, tableDef.Table, tableDef.Columns, oldRefs);
		}
		string text = destTable + EffectSuffix;
		string name = "trigger_" + text;
		EffectTriggerHelper instance = EffectTriggerHelper.Instance;
		list.AddRange(instance.Drop(name, tableDef.Table, SqlType));
		List<SourceTableColumnDefine> list3 = (from x in columns
			where x.IsGroup
			select x.Copy()).ToList();
		if (EffectMode && !string.IsNullOrEmpty(destTable) && tableDef.Columns.Any((SourceTableColumnDefine x) => x.IsGroup))
		{
			DatabaseTable databaseTable = Reader.Table(text);
			bool flag = false;
			if (databaseTable != null)
			{
				if (databaseTable.Columns.Count != list3.Count || !databaseTable.Columns.Select((DatabaseColumn x) => x.Name).SequenceEqual(list3.Select((SourceTableColumnDefine x) =>
				{
					string field2 = DefaultDateTimePartNames.GetField(x.Method, x.Field, out var ok2);
					return ok2 ? field2 : x.Field;
				})) || databaseTable.PrimaryKey == null || databaseTable.PrimaryKey.Columns.Count != databaseTable.Columns.Count || !databaseTable.PrimaryKey.Columns.SequenceEqual(databaseTable.Columns.Select((DatabaseColumn x) => x.Name)) || !list3.Select((SourceTableColumnDefine x) => x.Type).SequenceEqual(databaseTable.Columns.Select((DatabaseColumn x) => x.DbDataType), StringComparer.OrdinalIgnoreCase))
				{
					list.Add(migrationGenerator.DropTable(databaseTable));
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				databaseTable = new DatabaseTable
				{
					Name = text
				};
				foreach (SourceTableColumnDefine item in list3)
				{
					string columnName = item.Field;
					if (item.ExpandDateTime)
					{
						string field = DefaultDateTimePartNames.GetField(item.Method, item.Field, out var ok);
						if (ok)
						{
							columnName = field;
						}
					}
					DatabaseColumn databaseColumn = databaseTable.AddColumn(columnName, item.Type);
					databaseColumn.Nullable = item.Nullable;
					databaseColumn.Length = item.Length;
					databaseColumn.DefaultValue = item.DefaultValue;
				}
				DatabaseConstraint databaseConstraint = new DatabaseConstraint();
				databaseConstraint.ConstraintType = ConstraintType.PrimaryKey;
				databaseConstraint.Name = "FK_" + MD5Helper.ComputeHash(text);
				databaseConstraint.TableName = text;
				databaseConstraint.Columns.AddRange(databaseTable.Columns.Select((DatabaseColumn x) => x.Name));
				databaseTable.AddConstraint(databaseConstraint);
				list.Add(migrationGenerator.AddTable(databaseTable));
			}
		}
		else if (Reader.TableExists(text))
		{
			list.Add(TableHelper.CreateDropTable(text));
		}
		MergeHelper helper = new MergeHelper(SqlType);
		if (EffectTrigger)
		{
			list.AddRange(instance.Create(name, tableDef.Table, text, list3.Select((SourceTableColumnDefine x) =>
			{
				string text2 = x.Field;
				if (x.ExpandDateTime)
				{
					string field2 = DefaultDateTimePartNames.GetField(x.Method, x.Field, out var ok2);
					if (ok2)
					{
						text2 = field2;
					}
				}
				return new TriggerField(text2, "NEW." + helper.Wrap(text2), text2, x.Type, x.RawFormat);
			}), SqlType));
		}
		string name2 = destTable + "_imd";
		RealTriggerHelper instance2 = RealTriggerHelper.Instance;
		list.Add(instance2.Drop(name2, tableDef.Table, SqlType));
		if (ImmediatelyAggregate)
		{
			list.Add(instance2.Create(name2, destTable, tableDef, SqlType));
		}
		list2.AddRange(list);
		string arg = MD5Helper.ComputeHash(destTable + tableDef.Table);
		string viewName = string.Format(InsertQueryViewFormat, arg);
		string viewName2 = string.Format(UpdateQueryViewFormat, arg);
		list2.Add(ViewHelper.Drop(viewName, SqlType));
		list2.Add(ViewHelper.Drop(viewName2, SqlType));
		if (ViewMode)
		{
			CompileOptions compileOptions = null;
			if (EffectTrigger)
			{
				compileOptions = CompileOptions.EffectJoin(text);
				compileOptions.EffectTable = text;
				compileOptions.IncludeEffectJoin = true;
			}
			list2.Add(ViewHelper.Create(viewName, helper.CompileInsertSelect(destTable, tableDef, compileOptions), SqlType));
			list2.Add(ViewHelper.Create(viewName2, helper.CompileUpdateSelect(destTable, tableDef, compileOptions), SqlType));
		}
		return list2;
	}
}
