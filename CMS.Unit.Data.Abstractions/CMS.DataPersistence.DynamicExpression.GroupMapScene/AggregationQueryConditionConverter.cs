using System;
using System.Collections.Generic;
using CMS.DataPersistence.Data;
using CMS.Unit.DataConfig.Abstractions;
using DatabaseSchemaReader.DataSchema;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class AggregationQueryConditionConverter
{
	private readonly Dictionary<SqlType, AggregationQueryConditionHelperBase> _dicHelper = new Dictionary<SqlType, AggregationQueryConditionHelperBase>();

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	public AggregationQueryConditionConverter(IDataRuntimeConfig dataRuntimeConfig, MySqlAggregationQueryConditionHelper mySqlAggregationQueryConditionHelper, SQLServerAggregationQueryConditionHelper sqlServerAggregationQueryConditionHelper, PostgreSqlAggregationQueryConditionHelper postgreSqlAggregationQueryConditionHelper, SqliteAggregationQueryConditionHelper sqliteAggregationQueryConditionHelper)
	{
		_dicHelper.Add(SqlType.MySql, mySqlAggregationQueryConditionHelper);
		_dicHelper.Add(SqlType.SqlServer, sqlServerAggregationQueryConditionHelper);
		_dicHelper.Add(SqlType.PostgreSql, postgreSqlAggregationQueryConditionHelper);
		_dicHelper.Add(SqlType.SQLite, sqliteAggregationQueryConditionHelper);
		_dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
	}

	public string GenerateQueryCondition(string jsonString, MigratorTypeInfo? info, SqlType? sqlType = null)
	{
		if (!sqlType.HasValue)
		{
			sqlType = KnowsDbCode.GetSqlType(_dataRuntimeConfig.EngineCode);
		}
		if (!_dicHelper.TryGetValue(sqlType.Value, out AggregationQueryConditionHelperBase value))
		{
			throw new NotSupportedException($"不支持的数据类型 {sqlType}");
		}
		return value.GenerateQueryCondition(jsonString, info);
	}

	public string Test(SqlType? sqlType = null)
	{
		if (!sqlType.HasValue)
		{
			sqlType = KnowsDbCode.GetSqlType(_dataRuntimeConfig.EngineCode);
		}
		if (!_dicHelper.TryGetValue(sqlType.Value, out AggregationQueryConditionHelperBase value))
		{
			throw new NotSupportedException($"不支持的数据类型 {sqlType}");
		}
		return value.Test();
	}
}
