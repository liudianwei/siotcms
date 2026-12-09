using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.Unit.Data;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.SqlGen;
using FastBIRe;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.DataConfig.Abstractions;

public static class DataMigratorHelper
{
	static DataMigratorHelper()
	{
		AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", isEnabled: true);
	}

	public static async Task<MigrationService> GetMigrationServiceAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider)
	{
		string dbName = (await projectAccessor.GetProjectAsync()).Info.Id + "_data";
		return new MigrationService(provider.GetDbConnection(dbName));
	}

	public static async Task<int> RunDropAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName)
	{
		string dbName = (await projectAccessor.GetProjectAsync()).Info.Id + "_data";
		ISQLDatabaseCreateAdapter databaseCreateAdapter = provider.GetDatabaseCreateAdapter();
		using DbConnection dbc = provider.GetDbConnection(dbName);
		string sql = databaseCreateAdapter.GenericDropTableSql(tableName);
		return await dbc.ExecuteNonQueryAsync(sql);
	}

	public static async Task RunDefaultMigratorAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, ILogger logger, FilingTableTypes? types)
	{
		MigrationService ser = await GetMigrationServiceAsync(projectAccessor, provider);
		ser.Logger = (string s) =>
		{
			logger.LogInformation(s);
		};
		using (ser)
		{
			await ser.EnsureDatabaseCreatedAsync(ser.Database);
			await CreateTableIfNotExistsAsync(new DbMigration(ser.Connection), tableName, types.GetValueOrDefault());
			if (KnowsDbCode.IsSqlite(provider.Name))
			{
				await ser.ExecuteNonQueryAsync("PRAGMA journal_mode=WAL;");
			}
		}
	}

	private static async Task<int> CreateTableIfNotExistsAsync(DbMigration migration, string tableName, FilingTableTypes types, CancellationToken token = default(CancellationToken))
	{
		if (migration.Reader.TableExists(tableName))
		{
			return 0;
		}
		IMigrationGenerator migrationGenerator = migration.DdlGeneratorFactory.MigrationGenerator();
		DatabaseTable databaseTable = new DatabaseTable
		{
			Name = tableName
		};
		if (migration.Reader.SqlType == SqlType.PostgreSql)
		{
			databaseTable.AddColumn("_id", "bigserial", (DatabaseColumn x) =>
			{
				x.AddPrimaryKey("PK_" + tableName + "_id");
			});
		}
		else
		{
			databaseTable.AddColumn("_id", DbType.Int64, (DatabaseColumn x) =>
			{
				x.AddIdentity().AddPrimaryKey("PK_" + tableName + "_id");
			});
		}
		if (types == FilingTableTypes.Business)
		{
			databaseTable.AddColumn("记录时间", DbType.DateTime);
			databaseTable.AddColumn("更新时间", DbType.DateTime);
		}
		else
		{
			databaseTable.AddColumn("记录时间", DbType.DateTime, (DatabaseColumn x) =>
			{
				x.Nullable = false;
				if (migration.SqlType != SqlType.SQLite)
				{
					x.AddIndex("IDX_" + tableName + "_记录时间");
				}
			});
		}
		string sql = migrationGenerator.AddTable(databaseTable);
		return await migration.ExecuteNonQueryAsync(sql, token).ConfigureAwait(continueOnCapturedContext: true);
	}

	private static bool IsDatePart(HandleType type)
	{
		if ((uint)(type - 1) <= 7u)
		{
			return true;
		}
		return false;
	}

	public static async Task<int> RunAggerDataAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, string destName, IEnumerable<MigrateAggregationField> fields, ILogger logger, FilingTableTypes tableTypes)
	{
		int res = 0;
		string dbName = (await projectAccessor.GetProjectAsync()).Info.Id + "_data";
		MigrationService migSer = new MigrationService(provider.GetDbConnection(dbName));
		try
		{
			migSer.Connection.Open();
			if (migSer.SqlType == SqlType.SQLite)
			{
				await migSer.ExecuteNonQueryAsync("PRAGMA journal_mode=WAL;");
			}
			migSer.CommandTimeout = 0;
			MergeHelper mergeHelper = migSer.GetMergeHelper();
			SourceTableColumnBuilder builder = migSer.GetColumnBuilder();
			List<SourceTableColumnDefine> list = fields.Select((MigrateAggregationField x) => x.ToSourceDefine(builder, migSer.SqlType)).ToList();
			ExpressionReplement expressionReplement = ExpressionReplement.Create(migSer.SqlType);
			expressionReplement.SetColumns(list);
			expressionReplement.ReplaceFormual(list);
			list.Add(builder.DateTime("记录时间", "记录时间", ToRawMethod.Now, isGroup: false, onlySet: true).AllNotNull());
			if (tableTypes == FilingTableTypes.Business)
			{
				list.Add(builder.DateTime("更新时间", "更新时间", ToRawMethod.Now, isGroup: false, onlySet: true).AllNotNull());
			}
			SourceTableDefine sourceTableDefine = new SourceTableDefine(tableName, list);
			string text = mergeHelper.CompileInsert(destName, sourceTableDefine);
			string update = mergeHelper.CompileUpdate(destName, sourceTableDefine);
			try
			{
				logger.LogInformation("{sql}", text);
				int num = res;
				res = num + await migSer.ExecuteNonQueryAsync(text);
				logger.LogInformation("{sql}", update);
				num = res;
				res = num + await migSer.ExecuteNonQueryAsync(update);
			}
			catch (Exception ex)
			{
				logger.LogError(ex.ToString());
			}
		}
		finally
		{
			if (migSer != null)
			{
				((IDisposable)migSer).Dispose();
			}
		}
		return res;
	}

	public static async Task RunMigratorAggerAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, string destName, IEnumerable<MigrateAggregationField> fields, IEnumerable<MigrateFillingField> olds, ILogger logger, FilingTableTypes filingTableTypes, bool withEffect = true, bool cleanTable = false)
	{
		string text = (await projectAccessor.GetProjectAsync()).Info.Id + "_data";
		string dbName = (KnowsDbCode.IsSqlite(provider.Name) ? text : string.Empty);
		using (MigrationService migSer = new MigrationService(provider.GetDbConnection(dbName)))
		{
			migSer.Logger = (string s) =>
			{
				logger.LogInformation(s);
			};
			await migSer.EnsureDatabaseCreatedAsync(text);
			if (migSer.SqlType == SqlType.SQLite)
			{
				await migSer.ExecuteNonQueryAsync("PRAGMA journal_mode=WAL;");
			}
		}
		List<string> endSqls = new List<string>();
		if (fields.Any((MigrateAggregationField x) => IsDatePart(x.HandleType)))
		{
			using MigrationService migSer = await GetMigrationServiceAsync(projectAccessor, provider);
			DatabaseTable tb = migSer.Reader.Table(destName);
			if (tb != null)
			{
				MergeHelper helper = migSer.GetMergeHelper();
				foreach (MigrateAggregationField item in fields.Where((MigrateAggregationField x) => IsDatePart(x.HandleType)))
				{
					DatabaseColumn databaseColumn = tb.FindColumn(item.Name);
					if (databaseColumn != null && databaseColumn.DataType.IsString)
					{
						string value = TimeDataMigrationHelper.Sql(helper, helper.Wrap(item.Name), MigrateAggregationField.ToRaw(item.HandleType));
						if (!string.IsNullOrEmpty(value))
						{
							string text2 = $"UPDATE {helper.Wrap(destName)} SET {helper.Wrap(item.Name)} = {value}";
							logger.LogInformation("Begin migration for time {table}.{column}\n {sql}", destName, item.Name, text2);
							int num = await migSer.ExecuteNonQueryAsync(text2);
							logger.LogInformation("{table}.{column} effect {res}", destName, item.Name, num);
							endSqls.Add($"UPDATE {helper.Wrap(destName)} SET {helper.Wrap(item.Name)} = {helper.Wrap(item.Name)}");
						}
					}
				}
			}
		}
		await RunMigratorAsync(projectAccessor, provider, destName, fields.Cast<MigrateTableField>(), olds, logger, filingTableTypes);
		MigrationService migSer2 = await GetMigrationServiceAsync(projectAccessor, provider);
		try
		{
			await migSer2.Connection.OpenAsync();
			if (withEffect)
			{
				migSer2.EffectMode = true;
				migSer2.EffectTrigger = true;
			}
			migSer2.Logger = (string s) =>
			{
				logger.LogInformation(s);
			};
			SourceTableColumnBuilder builder = migSer2.GetColumnBuilder();
			List<SourceTableColumnDefine> columns = fields.Select((MigrateAggregationField x) => x.ToSourceDefine(builder, migSer2.SqlType)).ToList();
			List<TableColumnDefine> from = olds.Select((MigrateFillingField x) => x.ToDefine(builder, migSer2.SqlType)).ToList();
			TableService tableSer = new TableService(migSer2);
			SourceTableDefine t = new SourceTableDefine(tableName, columns);
			await tableSer.CreateTableIfNotExistsAsync(destName);
			await tableSer.MigrationAsync(destName, t, from, syncSource: false);
		}
		finally
		{
			if (migSer2 != null)
			{
				((IDisposable)migSer2).Dispose();
			}
		}
		MigrationService migSer3 = await GetMigrationServiceAsync(projectAccessor, provider);
		try
		{
			migSer3.Logger = (string s) =>
			{
				logger.LogInformation(s);
			};
			SourceTableColumnBuilder builder2 = migSer3.GetColumnBuilder();
			SourceTableDefine tableDef = new SourceTableDefine(tableName, fields.Select((MigrateAggregationField x) => x.ToSourceDefine(builder2, migSer3.SqlType)).ToList());
			try
			{
				if (migSer3.SqlType != SqlType.SQLite)
				{
					await migSer3.SyncIndexAutoAsync(destName, tableDef);
				}
			}
			catch (Exception)
			{
			}
			await migSer3.ExecuteNonQueryAsync(endSqls);
			if (cleanTable)
			{
				string sql = "DELETE FROM " + MergeHelper.GetMethodWrapper(migSer3.SqlType).Quto(destName) + ";";
				await migSer3.ExecuteNonQueryAsync(sql);
			}
		}
		finally
		{
			if (migSer3 != null)
			{
				((IDisposable)migSer3).Dispose();
			}
		}
	}

	public static Task RunMigratorAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, IEnumerable<MigrateTableField> fields, IEnumerable<MigrateTableField> olds, ILogger logger)
	{
		return RunMigratorAsync(projectAccessor, provider, tableName, fields, olds, logger, FilingTableTypes.Normal, false);
	}

	public static Task RunMigratorAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, IEnumerable<MigrateTableField> fields, IEnumerable<MigrateTableField> olds, ILogger logger, FilingTableTypes filingTableTypes)
	{
		return RunMigratorAsync(projectAccessor, provider, tableName, fields, olds, logger, filingTableTypes, false);
	}

	public static async Task RunMigratorAsync(IProjectAccessor projectAccessor, IDataSourceProvider provider, string tableName, IEnumerable<MigrateTableField> fields, IEnumerable<MigrateTableField> olds, ILogger logger, FilingTableTypes filingTableTypes, bool enableDefaultCompare = false)
	{
		string database = (await projectAccessor.GetProjectAsync()).Info.Id + "_data";
		provider.GetMethodWrapper();
		using (MigrationService migSer = new MigrationService(provider.GetDbConnection(string.Empty)))
		{
			migSer.Logger = (string s) =>
			{
				logger.LogInformation(s);
			};
			await migSer.EnsureDatabaseCreatedAsync(database);
		}
		MigrationService migSer2 = await GetMigrationServiceAsync(projectAccessor, provider);
		try
		{
			migSer2.Logger = (string s) =>
			{
				logger.LogInformation(s);
			};
			SourceTableColumnBuilder builder = migSer2.GetColumnBuilder();
			List<TableColumnDefine> needs = fields.Select((MigrateTableField x) => x.ToDefine(builder, migSer2.SqlType)).ToList();
			List<TableColumnDefine> from = olds.Select((MigrateTableField x) => x.ToDefine(builder, migSer2.SqlType)).ToList();
			TableService tableSer = new TableService(migSer2);
			await CreateTableIfNotExistsAsync(migSer2, tableName, filingTableTypes);
			tableSer.Migration.EnableDefaultCompare = enableDefaultCompare;
			await tableSer.MigrationAsync(tableName, needs, from);
		}
		finally
		{
			if (migSer2 != null)
			{
				((IDisposable)migSer2).Dispose();
			}
		}
	}

	public static MigrateFillingField ModelTimeField(IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return new MigrateFillingField("记录时间", "记录时间", FieldType.日期, providers, tableId);
	}

	public static MigrateFillingField[] BusinessModelTimeField(IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return new MigrateFillingField[2]
		{
			new MigrateFillingField("记录时间", "记录时间", FieldType.日期, providers, tableId),
			new MigrateFillingField("更新时间", "更新时间", FieldType.日期, providers, tableId)
		};
	}

	public static MigrateFillingField ConvertToMig(FilingTableField field, IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return new MigrateFillingField(field.Id, field.FieldName, field.FieldType, providers, tableId)
		{
			Length = field.Length,
			Order = field.Order,
			IsIndex = field.IsIndex,
			Nullable = field.Nullable,
			DefaultValue = field.DefaultValue
		};
	}

	public static MigrateFillingField ConvertToMig(AggregateTableField field, IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return new MigrateFillingField(field.Id, field.FieldName, field.FieldType, providers, tableId)
		{
			Length = field.Length,
			Order = field.Order,
			IsIndex = field.IsIndex,
			Nullable = field.Nullable,
			DefaultValue = field.DefaultValue
		};
	}

	public static FieldType GetHandleType(FilingTableField field, out int? strLen)
	{
		strLen = null;
		return field.FieldType;
	}

	public static MigrateAggregationField ConvertToMig(AggregateTableField field, MigrateFillingField? fillingField, IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return new MigrateAggregationField(field.Id, field.FieldName, field.FieldType, fillingField, providers, tableId)
		{
			HandleType = field.HandleType,
			IsGroup = (field.GroupType == GroupType.分组),
			OnlySet = (field.FieldName == "记录时间"),
			SourceNullable = (field.FieldName != "记录时间"),
			Function = field.Formula,
			Length = field.Length
		};
	}
}
