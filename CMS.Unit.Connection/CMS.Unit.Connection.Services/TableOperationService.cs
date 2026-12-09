using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Ao.Stock.Kata;
using Ao.Stock.Querying;
using CMS.ConfigDb;
using CMS.DBDynamicAccess.Abstractions;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.Exceptions;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.Commons;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Dtos.DiagramQueries;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Models.Enums.DiagramQueries;
using CMS.Unit.Connection.Services.DatabaseConverter;
using CMS.Unit.Connection.Utils;
using CMS.Unit.Data;
using CMS.Unit.RuntimeValue.Abstractions;
using DatabaseSchemaReader.DataSchema;
using Microsoft.EntityFrameworkCore;
using SqlKata;
using SqlKata.Compilers;
using SqlParser;
using SqlParser.Ast;

namespace CMS.Unit.Connection.Services;

public class TableOperationService : ITableOperationService
{
	private readonly ConfigDbContext _configDbContext;

	private readonly IDBDynamicAccessorFactory _dynamicAccessorFactory;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectConnectionStringProvider _projectConnectionStringProvider;

	private readonly AggregationQueryConditionConverter _aggregationQueryConditionConverter;

	private readonly DatabaseConverterFactory _databaseConverterFactory;

	private readonly IProjectAccessor _projectAccessor;

	private const string TableReplacementWithBacktick = "`_$TABLE$_`";

	private const string DimensionPrefix = "D";

	public TableOperationService(ConfigDbContext configDbContext, IDBDynamicAccessorFactory dynamicAccessorFactory, IExpressionExecutor expressionExecutor, AggregationQueryConditionConverter aggregationQueryConditionConverter, DatabaseConverterFactory databaseConverterFactory, IDataRuntimeConfig dataRuntimeConfig, IProjectConnectionStringProvider projectConnectionStringProvider, IProjectAccessor projectAccessor)
	{
		_configDbContext = configDbContext;
		_aggregationQueryConditionConverter = aggregationQueryConditionConverter;
		_databaseConverterFactory = databaseConverterFactory;
		_expressionExecutor = expressionExecutor;
		_dynamicAccessorFactory = dynamicAccessorFactory;
		_dataRuntimeConfig = dataRuntimeConfig;
		_projectConnectionStringProvider = projectConnectionStringProvider;
		_projectAccessor = projectAccessor;
	}

	public async Task<int> InsertAsync(long tableId, IEnumerable<IDictionary<string, object?>> values)
	{
		List<IDictionary<string, object>> valueList = values.ToList();
		if (valueList.Count == 0)
		{
			return 0;
		}
		DBConnectionItem tableItem = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		IDatabaseConverter converter = _databaseConverterFactory.GetConverter(connectionItem.DatabaseType);
		foreach (IDictionary<string, object> item in valueList)
		{
			converter.ConvertInsertValues(fields, item);
		}
		await dynamicAccessor.BatchInsert(tableItem.MappingTableName, valueList).ConfigureAwait(continueOnCapturedContext: false);
		return valueList.Count;
	}

	public async Task<int> UpdateAsync(long tableId, IDictionary<string, object?> values, IEnumerable<Condition> conditions)
	{
		DBConnectionItem tableItem = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		List<object> list = (await GetTableData(dynamicAccessor, tableItem, connectionItem, conditions, Array.Empty<Sorting>()).ConfigureAwait(continueOnCapturedContext: false)).ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		_databaseConverterFactory.GetConverter(connectionItem.DatabaseType).ConvertEntityValues(fields, values);
		object[] objects = list.Select((object x) => DynamicTypeBuilder.ObjectPropertiesSet(x, values)).ToArray();
		await dynamicAccessor.UpdateRange(objects).ConfigureAwait(continueOnCapturedContext: false);
		return objects.Length;
	}

	public async Task<int> DeleteAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0)
	{
		DBConnectionItem tableItem = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		object[] data = (await GetTableData(dynamicAccessor, tableItem, connectionItem, conditions, sorting, limit).ConfigureAwait(continueOnCapturedContext: false)).ToArray();
		if (data.Length == 0)
		{
			return 0;
		}
		await dynamicAccessor.RemoveRange(data).ConfigureAwait(continueOnCapturedContext: false);
		return data.Length;
	}

	public async Task<IEnumerable<IDictionary<string, object?>>> QueryToWriteAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0)
	{
		DBConnectionItem tableItem = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<IDictionary<string, object>> source = ((tableItem.ItemType != DBConnectionItemType.DataTable) ? (await GetQueryData(connectionItem, tableItem, conditions, sorting, limit).ConfigureAwait(continueOnCapturedContext: false)) : ToDictionary(await GetTableData(dynamicAccessor, tableItem, connectionItem, conditions, sorting, limit).ConfigureAwait(continueOnCapturedContext: false)));
		List<IDictionary<string, object>> list = source.ToList();
		if (list.Count == 0)
		{
			return list;
		}
		List<DBTableField> tableFields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		List<TableFieldModel> fields = ToTableFieldModels(tableFields);
		return await dynamicAccessor.DataAdaptConvert(fields, list).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<IDictionary<string, object?>>> QueryAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0)
	{
		DBConnectionItem tableItem = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<IDictionary<string, object>> source = ((tableItem.ItemType != DBConnectionItemType.DataTable) ? (await GetQueryData(connectionItem, tableItem, conditions, sorting, limit).ConfigureAwait(continueOnCapturedContext: false)) : ToDictionary(await GetTableData(dynamicAccessor, tableItem, connectionItem, conditions, sorting, limit).ConfigureAwait(continueOnCapturedContext: false)));
		List<IDictionary<string, object>> list = source.ToList();
		if (list.Count == 0)
		{
			return list;
		}
		List<DBTableField> tableFields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		List<TableFieldModel> fields = ToTableFieldModels(tableFields);
		return await dynamicAccessor.DataAdaptConvert(fields, list).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<DBConnectionItemSimpleDto>> GetItemsAsync(DBConnectionItemType itemType = DBConnectionItemType.None)
	{
		IQueryable<DBConnectionItem> source = _configDbContext.DBConnectionItems;
		if (itemType != DBConnectionItemType.None)
		{
			source = source.Where((DBConnectionItem x) => (int)x.ItemType == (int)itemType);
		}
		return (await (from x in source
			orderby x.ConnectionItemId, x.Name
			select x).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).Select(ToDbItemSimpleDto);
	}

	public async Task<DBConnectionItemSimpleDto> GetItemAsync(long tableId)
	{
		DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FindAsync(tableId).ConfigureAwait(continueOnCapturedContext: false);
		if (dBConnectionItem == null)
		{
			throw new CMSArgumentException("数据表或查询不存在");
		}
		return ToDbItemSimpleDto(dBConnectionItem);
	}

	public async Task<IEnumerable<DataTableFieldDto>> GetFieldsAsync(long tableId)
	{
		DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FirstOrDefaultAsync((DBConnectionItem x) => x.Id == tableId).ConfigureAwait(continueOnCapturedContext: false);
		if (dBConnectionItem == null)
		{
			return Array.Empty<DataTableFieldDto>();
		}
		return from x in JsonSerializer.Deserialize<List<DBTableField>>(dBConnectionItem.TableFields)
			select new DataTableFieldDto
			{
				Id = x.FieldName,
				FilingTableId = tableId.ToString(),
				FieldName = x.Alias,
				FieldType = SqlHelper.ToFieldType(x.FieldType),
				Nullable = true,
				IsIndex = false
			};
	}

	public async Task<IEnumerable<TreeNode>> GetTreeAsync(DBConnectionItemType type = DBConnectionItemType.None)
	{
		List<ConnectionItem> connectionItems = await _configDbContext.ConnectionItems.Where((ConnectionItem a) => (int)a.ConnectionType == 5).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		IQueryable<DBConnectionItem> source = _configDbContext.DBConnectionItems;
		if (type != DBConnectionItemType.None)
		{
			source = source.Where((DBConnectionItem a) => (int)a.ItemType == (int)type);
		}
		List<DBConnectionItem> list = await source.ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<TreeNode> list2 = new List<TreeNode>();
		foreach (ConnectionItem item2 in connectionItems)
		{
			TreeNode treeNode = new TreeNode
			{
				Id = item2.Id.ToString(),
				Name = item2.Name,
				NodeType = NodeType.Folder,
				ParentId = string.Empty,
				Enable = (item2.Status == StatusType.Active)
			};
			List<TreeNode> list3 = new List<TreeNode>();
			foreach (DBConnectionItem item3 in list)
			{
				if (item3.ConnectionItemId == item2.Id)
				{
					TreeNode item = new TreeNode
					{
						Id = item3.Id.ToString(),
						Name = item3.Name,
						NodeType = NodeType.Table,
						ParentId = item3.ConnectionItemId.ToString(),
						Enable = (item3.Status == StatusType.Active)
					};
					list3.Add(item);
				}
			}
			treeNode.Children = list3.ToArray();
			list2.Add(treeNode);
		}
		return list2;
	}

	private async Task<IEnumerable<IDictionary<string, object?>>> GetQueryData(ConnectionItem connectionItem, DBConnectionItem dbItem, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit)
	{
		SqlParser.Ast.Query query = new Parser().ParseSql(dbItem.QuerySql).First().AsQuery();
		bool topSpecified = connectionItem.DatabaseType == DatabaseType.SqlServer;
		string subSql = SqlParserHelper.ToLimitSql(query, 0, topSpecified, out List<string> expressions);
		IDictionary<string, object?> parameters = await SqlParserHelper.CreateParameters(expressions, _expressionExecutor).ConfigureAwait(continueOnCapturedContext: false);
		StringBuilder sql = ((!topSpecified || limit <= 0) ? new StringBuilder("SELECT * FROM (").Append(subSql).Append(") AS _t_ ") : new StringBuilder("SELECT TOP ").Append(limit).Append(" * FROM (").Append(subSql)
			.Append(") AS _t_ "));
		string text = ToWhereClause(conditions, parameters);
		if (text.Length > 0)
		{
			sql.Append(" WHERE ").Append(text);
		}
		string text2 = ToOrderByClause(sorting);
		if (text2.Length > 0)
		{
			sql.Append(" ORDER BY ").Append(text2);
		}
		if (!topSpecified && limit > 0)
		{
			sql.Append(" LIMIT ").Append(limit);
		}
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		return await dynamicAccessor.QueryData(sql.ToString(), parameters).ConfigureAwait(continueOnCapturedContext: false);
	}

	private string ToWhereClause(IEnumerable<Condition> conditions, IDictionary<string, object?> parameters)
	{
		int num = parameters.Count;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Condition condition in conditions)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" AND ");
			}
			switch (condition.Operator)
			{
			case OperatorType.Equal:
			{
				string text9 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" = ").Append(text9);
				parameters.Add(text9, condition.Value1);
				break;
			}
			case OperatorType.NotEqual:
			{
				string text8 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" != ").Append(text8);
				parameters.Add(text8, condition.Value1);
				break;
			}
			case OperatorType.GreaterThan:
			{
				string text7 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" > ").Append(text7);
				parameters.Add(text7, condition.Value1);
				break;
			}
			case OperatorType.GreaterThanOrEqual:
			{
				string text6 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" >= ").Append(text6);
				parameters.Add(text6, condition.Value1);
				break;
			}
			case OperatorType.LessThan:
			{
				string text5 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" < ").Append(text5);
				parameters.Add(text5, condition.Value1);
				break;
			}
			case OperatorType.LessThanOrEqual:
			{
				string text4 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" <= ").Append(text4);
				parameters.Add(text4, condition.Value1);
				break;
			}
			case OperatorType.IsNull:
				stringBuilder.Append(condition.Field).Append(" IS NULL");
				break;
			case OperatorType.IsNotNull:
				stringBuilder.Append(condition.Field).Append(" IS NOT NULL");
				break;
			case OperatorType.Between:
			{
				string text3 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" LIKE ").Append(text3);
				parameters.Add(text3, $"%{condition.Value1}%");
				break;
			}
			case OperatorType.ReBetween:
			{
				string text2 = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" NOT LIKE ").Append(text2);
				parameters.Add(text2, $"%{condition.Value1}%");
				break;
			}
			case OperatorType.Like:
			{
				string text = "@Parameter" + num;
				num++;
				stringBuilder.Append(condition.Field).Append(" LIKE ").Append(text);
				parameters.Add(text, $"%{condition.Value1}%");
				break;
			}
			}
		}
		return stringBuilder.ToString();
	}

	private async Task<IEnumerable<object>> GetTableData(IDBDynamicAccessor dynamicAccessor, DBConnectionItem tableItem, ConnectionItem connectionItem, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0)
	{
		List<DBTableField> tableFields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		if (tableFields.Count == 0)
		{
			return Array.Empty<object>();
		}
		string businessIdentification = ServiceHelper.BusinessIdentificationGet(tableItem);
		await AddDbSetModel(tableItem, connectionItem, dynamicAccessor).ConfigureAwait(continueOnCapturedContext: false);
		IQueryable<object> source = await dynamicAccessor.DbSetGet(businessIdentification, tableItem.MappingTableName).ConfigureAwait(continueOnCapturedContext: false);
		string text = ToWhereClause(conditions, tableFields);
		if (text.Length > 0)
		{
			source = source.Where(text);
		}
		string text2 = ToOrderByClause(sorting);
		if (text2.Length > 0)
		{
			source = source.OrderBy(text2);
		}
		if (limit > 0)
		{
			source = source.Take(limit);
		}
		return await source.ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task AddDbSetModel(DBConnectionItem tableItem, ConnectionItem connectionItem, IDBDynamicAccessor dynamicAccessor)
	{
		List<DBTableField> list = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		Dictionary<string, Type> entityProperties = list.ToDictionary((DBTableField a) => a.FieldName, (DBTableField b) => DbTypeConverter.GetClrType(b.FieldType, DatabaseTypeConvert(connectionItem.DatabaseType)));
		DBTableField dBTableField = list.FirstOrDefault((DBTableField a) => a.IsPrimaryKey);
		string primaryKey = ((dBTableField == null) ? string.Empty : dBTableField.FieldName);
		string businessIdentification = ServiceHelper.BusinessIdentificationGet(tableItem);
		List<DBSetsAddModel> entitySets = new List<DBSetsAddModel>
		{
			new DBSetsAddModel
			{
				BusinessIdentification = businessIdentification,
				EntityClassName = tableItem.MappingTableName,
				EntityProperties = entityProperties,
				AttributeBuilders = ServiceHelper.ResolveAttributes(list),
				PrimaryKey = primaryKey
			}
		};
		await dynamicAccessor.DBSetsAdd(entitySets).ConfigureAwait(continueOnCapturedContext: false);
	}

	private IEnumerable<IDictionary<string, object>> ToDictionary(IEnumerable<object> data)
	{
		return JsonSerializer.Deserialize<List<IDictionary<string, object>>>(JsonSerializer.Serialize(data));
	}

	private string ToWhereClause(IEnumerable<Condition> conditions, List<DBTableField> fields)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Condition condition in conditions)
		{
			DBTableField dBTableField = fields.FirstOrDefault((DBTableField x) => x.FieldName == condition.Field);
			if (dBTableField != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" and ");
				}
				FieldType fieldType = SqlHelper.ToFieldType(dBTableField.FieldType);
				switch (condition.Operator)
				{
				case OperatorType.Equal:
					AppendCondition(stringBuilder, condition.Field, fieldType, "==", condition.Value1);
					break;
				case OperatorType.NotEqual:
					AppendCondition(stringBuilder, condition.Field, fieldType, "!=", condition.Value1);
					break;
				case OperatorType.GreaterThan:
					AppendCondition(stringBuilder, condition.Field, fieldType, ">", condition.Value1);
					break;
				case OperatorType.GreaterThanOrEqual:
					AppendCondition(stringBuilder, condition.Field, fieldType, ">=", condition.Value1);
					break;
				case OperatorType.LessThan:
					AppendCondition(stringBuilder, condition.Field, fieldType, "<", condition.Value1);
					break;
				case OperatorType.LessThanOrEqual:
					AppendCondition(stringBuilder, condition.Field, fieldType, "<=", condition.Value1);
					break;
				case OperatorType.IsNull:
					stringBuilder.Append(condition.Field).Append(" == null");
					break;
				case OperatorType.IsNotNull:
					stringBuilder.Append(condition.Field).Append(" != null");
					break;
				case OperatorType.Between:
					stringBuilder.Append(condition.Field).Append(".Contains(\"").Append(condition.Value1)
						.Append("\")");
					break;
				case OperatorType.ReBetween:
					stringBuilder.Append(condition.Field).Append(" NOT LIKE \"").Append(condition.Value1)
						.Append('"');
					break;
				case OperatorType.Like:
					stringBuilder.Append(condition.Field).Append(".Contains(\"").Append(condition.Value1)
						.Append("\")");
					break;
				}
			}
		}
		return stringBuilder.ToString();
	}

	private void AppendCondition(StringBuilder sb, string field, FieldType fieldType, string @operator, object? value)
	{
		sb.Append(field).Append(' ').Append(@operator)
			.Append(' ');
		if (fieldType == FieldType.文本 || fieldType == FieldType.日期)
		{
			AppendString(sb, value);
		}
		else if (value == null || string.IsNullOrEmpty(value.ToString()))
		{
			sb.Append("null");
		}
		else
		{
			sb.Append(value);
		}
	}

	private void AppendString(StringBuilder sb, object? value)
	{
		if (value == null)
		{
			sb.Append("null");
		}
		else
		{
			sb.Append('"').Append(value).Append('"');
		}
	}

	private string ToOrderByClause(IEnumerable<Sorting> sortingList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Sorting sorting in sortingList)
		{
			if (sorting.Type != SortType.None)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(sorting.Field);
				stringBuilder.Append(sorting.Type switch
				{
					SortType.Ascending => " ASC", 
					SortType.AscendingDescending => " DESC", 
					_ => "", 
				});
			}
		}
		return stringBuilder.ToString();
	}

	private async Task<IDBDynamicAccessor> DbDynamicAccessorGet(ConnectionItem connectionItem)
	{
		DBDynamicAccessorOptions dBDynamicAccessorOptions = ServiceHelper.CreateDynamicAccessorOptions(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig, _projectAccessor);
		_ = dBDynamicAccessorOptions.DatabaseType;
		if (dBDynamicAccessorOptions.DatabaseType == DynamicAccessDatabaseType.None)
		{
			DynamicAccessDatabaseType databaseType = DatabaseTypeConvert(connectionItem.DatabaseType);
			dBDynamicAccessorOptions.DatabaseType = databaseType;
		}
		return await _dynamicAccessorFactory.CreateDbDynamicAccessor(dBDynamicAccessorOptions).ConfigureAwait(continueOnCapturedContext: false);
	}

	private DynamicAccessDatabaseType DatabaseTypeConvert(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.MySQL => DynamicAccessDatabaseType.MySQL, 
			DatabaseType.Sqlite => DynamicAccessDatabaseType.Sqlite, 
			DatabaseType.SqlServer => DynamicAccessDatabaseType.SqlServer, 
			DatabaseType.PostgreSql => DynamicAccessDatabaseType.PostgreSql, 
			_ => throw new Exception("暂不支持传入格式的数据库"), 
		};
	}

	private DBConnectionItem GetTableItemAsync(long tableId, out ConnectionItem connectionItem)
	{
		var anon = (from a in _configDbContext.ConnectionItems
			join b in _configDbContext.DBConnectionItems on a.Id equals b.ConnectionItemId
			where b.Id == tableId
			select new
			{
				ConnectionItem = a,
				DBConnectionItem = b
			}).ToList().FirstOrDefault();
		if (anon == null)
		{
			throw new Exception("数据表或查询不存在");
		}
		connectionItem = anon.ConnectionItem;
		ServiceHelper.FixDatabaseType(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig);
		return anon.DBConnectionItem;
	}

	private DBConnectionItemSimpleDto ToDbItemSimpleDto(DBConnectionItem x)
	{
		return new DBConnectionItemSimpleDto
		{
			Id = x.Id,
			ConnectionItemId = x.ConnectionItemId,
			Name = x.Name,
			ItemType = x.ItemType
		};
	}

	private List<TableFieldModel> ToTableFieldModels(List<DBTableField> tableFields)
	{
		List<TableFieldModel> list = new List<TableFieldModel>();
		foreach (DBTableField tableField in tableFields)
		{
			list.Add(new TableFieldModel
			{
				ColumnName = tableField.FieldName,
				DataType = tableField.FieldType,
				IsPrimaryKey = tableField.IsPrimaryKey
			});
		}
		return list;
	}

	public async Task<object> ExecuteReaderAsync(long tableId, string sql, IDictionary<string, object?> parameters, Func<IDataReader, object> func)
	{
		DBConnectionItem tableItemAsync = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		sql = await FixSql(sql, connectionItem, tableItemAsync, parameters).ConfigureAwait(continueOnCapturedContext: false);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		return await dynamicAccessor.ExecuteReader(sql, parameters, func).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<long> CountQueryAsync(long tableId, string sql, IDictionary<string, object?> parameters)
	{
		return Convert.ToInt64(await QuerySingleAsync(tableId, sql, parameters).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<object?> QuerySingleAsync(long tableId, string sql, IDictionary<string, object?> parameters)
	{
		DBConnectionItem tableItemAsync = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		sql = await FixSql(sql, connectionItem, tableItemAsync, parameters).ConfigureAwait(continueOnCapturedContext: false);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		List<IDictionary<string, object>> list = (await dynamicAccessor.QueryData(sql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return list.First().Values.First();
	}

	public async Task<(object DataReader, long? Total)> ExecuteReaderAsync(DiagramQueryDto queryDto, Func<IDataReader, object> func)
	{
		DBConnectionItem tableItemAsync = GetTableItemAsync(queryDto.DataSetId, out ConnectionItem connectionItem);
		SqlKata.Query query = CreateQuery(tableItemAsync, connectionItem.DatabaseType, queryDto, out IDictionary<string, object?> parameters);
		Compiler compiler = GetKataCompiler(connectionItem.DatabaseType);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		long? total = await GetTotalAsync(query.Clone(), compiler, dynamicAccessor, queryDto, parameters).ConfigureAwait(continueOnCapturedContext: false);
		query = BuildLimit(queryDto, query);
		string querySql = compiler.Compile(query).ToString();
		return (DataReader: await dynamicAccessor.ExecuteReader(querySql, parameters, func).ConfigureAwait(continueOnCapturedContext: false), Total: total);
	}

	public async Task<Dictionary<string, Dictionary<string, object>>> QueryMergeAsync(DiagramQueryDto queryDto)
	{
		Dictionary<string, Dictionary<string, object>> result = new Dictionary<string, Dictionary<string, object>>();
		List<MeasureDto> measures = queryDto.Measures.Where((MeasureDto a) => a.MergeType != MergeType.None).ToList();
		if (measures.Count == 0)
		{
			return result;
		}
		DBConnectionItem tableItem = GetTableItemAsync(queryDto.DataSetId, out ConnectionItem connectionItem);
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		Compiler compiler = GetKataCompiler(connectionItem.DatabaseType);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		foreach (MeasureDto measure in measures)
		{
			string value = GetFieldByName(fields, measure.FieldName)?.Alias ?? measure.FieldName;
			string key = $"{value}({(int)measure.Mode})";
			if (!result.TryGetValue(key, out Dictionary<string, object> map))
			{
				map = (result[key] = new Dictionary<string, object>());
			}
			DiagramQueryDto diagramQueryDto = queryDto.Clone();
			diagramQueryDto.Measures = new List<MeasureDto> { measure };
			SqlKata.Query query = CreateQuery(tableItem, connectionItem.DatabaseType, diagramQueryDto, out IDictionary<string, object> parameters);
			SqlKata.Query query2 = new SqlKata.Query().FromRaw($"({compiler.Compile(query)}) as tmpdb").SelectRaw(measure.MergeType.ToString() + "(" + measure.ReplaceId + ")");
			string sql = compiler.Compile(query2).ToString();
			object value2 = await QuerySingleAsync(sql, parameters, dynamicAccessor).ConfigureAwait(continueOnCapturedContext: false);
			map[((int)measure.MergeType).ToString()] = value2;
			map = null;
		}
		return result;
	}

	public async Task<object> QueryColumnAsync(long tableId, string fieldName, int? limit, bool distinct, Func<IDataReader, object> func)
	{
		DBConnectionItem tableItemAsync = GetTableItemAsync(tableId, out ConnectionItem connectionItem);
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItemAsync.TableFields);
		DBTableField fieldByAlias = GetFieldByAlias(fields, fieldName);
		SqlKata.Query query = CreateQuery(tableItemAsync, connectionItem.DatabaseType, out IDictionary<string, object?> parameters);
		query = query.Select(fieldByAlias.FieldName);
		if (distinct)
		{
			query.Distinct();
		}
		if (limit.HasValue)
		{
			query = query.Limit(limit.Value);
		}
		if (connectionItem.DatabaseType == DatabaseType.SqlServer)
		{
			query = query.OrderBy(fieldByAlias.FieldName);
		}
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		string querySql = GetKataCompiler(connectionItem.DatabaseType).Compile(query).ToString();
		return await dynamicAccessor.ExecuteReader(querySql, parameters, func).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<long> QueryCountAsync(DiagramQueryDto queryDto)
	{
		DBConnectionItem tableItemAsync = GetTableItemAsync(queryDto.DataSetId, out ConnectionItem connectionItem);
		SqlKata.Query query = CreateQuery(tableItemAsync, connectionItem.DatabaseType, out IDictionary<string, object?> parameters);
		query = query.SelectRaw("1 AS tmpcol");
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItemAsync.TableFields);
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = GetMetadataVisitor(query, connectionItem.DatabaseType);
		IMethodWrapper methodWrapper = GetMethodWrapper(connectionItem.DatabaseType);
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		multipleQueryMetadata.Add(BuildFilterMetadata(queryDto.Filters, methodWrapper, fields, connectionItem.DatabaseType));
		if (!string.IsNullOrWhiteSpace(queryDto.WhereJson))
		{
			SqlType value = ToSqlType(connectionItem.DatabaseType);
			string jsonString = FixWhereJson(queryDto.WhereJson, fields);
			string raw = _aggregationQueryConditionConverter.GenerateQueryCondition(jsonString, null, value);
			multipleQueryMetadata.Add(new FilterMetadata(new RawMetadata(raw)));
		}
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		string text = GetKataCompiler(connectionItem.DatabaseType).Compile(query).ToString();
		string sql = "SELECT COUNT(*) FROM (" + text + ") AS tmp;";
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		return Convert.ToInt64((await dynamicAccessor.QueryData(sql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList().First().Values.First());
	}

	public async Task<object?> QueryReportSubAsync(ReportQueryDto queryDto, Func<IDataReader, object> func)
	{
		if (queryDto.Dimensions.Count == 0)
		{
			return null;
		}
		if (queryDto.ForeignKeys.Count > 0 && queryDto.MainResult.Count == 0)
		{
			return null;
		}
		DBConnectionItem tableItemAsync = GetTableItemAsync(queryDto.DataSetId, out ConnectionItem connectionItem);
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItemAsync.TableFields);
		SqlType sqlType = ToSqlType(connectionItem.DatabaseType);
		IMethodWrapper methodWrapper = GetMethodWrapper(connectionItem.DatabaseType);
		SqlKata.Query query = CreateQuery(tableItemAsync, connectionItem.DatabaseType, queryDto.DataSetAlias, out IDictionary<string, object?> parameters);
		string sql = GetKataCompiler(connectionItem.DatabaseType).Compile(query).ToString();
		ExpressionReplement leftFunc = ExpressionReplement.Create(sqlType);
		foreach (DBTableField item2 in fields)
		{
			string text = methodWrapper.Quto(queryDto.DataSetAlias) + "." + methodWrapper.Quto(item2.FieldName);
			if (leftFunc.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
			{
				text = leftFunc.FunctionMapper.Cast(text, DbType.String);
			}
			leftFunc.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem(item2.Alias, text)
			});
		}
		ForeignKeyDto foreignKey = queryDto.ForeignKeys.First();
		long sourceDataSetId = foreignKey.SourceDataSetId;
		ExpressionReplement expressionReplement = ExpressionReplement.Create(sqlType);
		foreach (DBTableField item3 in fields)
		{
			string text2 = methodWrapper.Quto(queryDto.DataSetAlias) + "." + methodWrapper.Quto(item3.FieldName);
			if (expressionReplement.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
			{
				text2 = expressionReplement.FunctionMapper.Cast(text2, DbType.String);
			}
			expressionReplement.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem(item3.Alias, text2)
			});
		}
		ExpressionReplement mainFunc = ExpressionReplement.Create(sqlType);
		foreach (DBTableField item4 in JsonSerializer.Deserialize<List<DBTableField>>((await _configDbContext.DBConnectionItems.FindAsync(sourceDataSetId).ConfigureAwait(continueOnCapturedContext: false)).TableFields))
		{
			string text3 = methodWrapper.Quto(queryDto.MainAlias) + "." + methodWrapper.Quto(item4.FieldName);
			if (mainFunc.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
			{
				text3 = mainFunc.FunctionMapper.Cast(text3, DbType.String);
			}
			mainFunc.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem(item4.Alias, text3)
			});
		}
		_ = string.Empty;
		string text4;
		if (!string.IsNullOrEmpty(foreignKey.DestinationFieldFunc))
		{
			try
			{
				text4 = leftFunc.Interpreter.Eval(foreignKey.DestinationFieldFunc).ToString();
			}
			catch (Exception)
			{
				text4 = foreignKey.DestinationFieldFunc;
			}
		}
		else
		{
			text4 = methodWrapper.Quto(queryDto.DataSetAlias) + "." + methodWrapper.Quto(foreignKey.DestinationField);
		}
		List<string> list = new List<string>();
		foreach (Dictionary<string, object> item5 in queryDto.MainResult)
		{
			string text5 = methodWrapper.WrapValue(item5[foreignKey.SourceAlias]);
			list.Add(text4 + "=" + text5);
		}
		string value = string.Join(" OR ", list);
		if (list.Count == 0)
		{
			value = "1=1";
		}
		List<string> list2 = new List<string>();
		list2.Add(text4 + " AS " + foreignKey.DestAlias);
		foreach (DimensionDto dimension in queryDto.Dimensions)
		{
			DBTableField fieldByAlias = GetFieldByAlias(fields, dimension.FieldName);
			if (fieldByAlias == null)
			{
				throw new ArgumentException(dimension.FieldName);
			}
			string item = $"{methodWrapper.Quto(queryDto.DataSetAlias)}.{methodWrapper.Quto(fieldByAlias.FieldName)} AS {queryDto.DataSetAlias}_{fieldByAlias.FieldName}";
			list2.Add(item);
		}
		StringBuilder subSql = new StringBuilder("SELECT ");
		subSql.Append(string.Join(", ", list2));
		subSql.Append(" FROM (SELECT *, row_number() over (partition by ");
		subSql.Append(text4);
		if (connectionItem.DatabaseType == DatabaseType.SqlServer)
		{
			subSql.Append(" ORDER BY ").Append(text4);
		}
		subSql.Append(") AS rn FROM (").Append(sql).Append(") AS ");
		subSql.Append(methodWrapper.Quto(queryDto.DataSetAlias));
		subSql.Append(" WHERE ").Append(value).Append(") AS ");
		subSql.Append(methodWrapper.Quto(queryDto.DataSetAlias));
		subSql.Append(" WHERE rn<=").Append(queryDto.SubLimit.Value);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		return await dynamicAccessor.ExecuteReader(subSql.ToString(), parameters, func).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<object?> QueryReportMainAsync(ReportQueryDto queryDto, Func<IDataReader, object> func)
	{
		if (queryDto.Dimensions.Count == 0)
		{
			return null;
		}
		DBConnectionItem tableItemAsync = GetTableItemAsync(queryDto.DataSetId, out ConnectionItem connectionItem);
		SqlKata.Query query = CreateQuery(tableItemAsync, connectionItem.DatabaseType, queryDto.DataSetAlias, out IDictionary<string, object?> parameters);
		List<DBTableField> list = JsonSerializer.Deserialize<List<DBTableField>>(tableItemAsync.TableFields);
		SqlType sqlType = ToSqlType(connectionItem.DatabaseType);
		IMethodWrapper methodWrapper = GetMethodWrapper(connectionItem.DatabaseType);
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		multipleQueryMetadata.Add(BuildFilterMetadata(queryDto.Filters, methodWrapper, list, connectionItem.DatabaseType));
		if (!string.IsNullOrWhiteSpace(queryDto.WhereJson))
		{
			string jsonString = FixWhereJson(queryDto.WhereJson, list);
			string raw = _aggregationQueryConditionConverter.GenerateQueryCondition(jsonString, null, sqlType);
			multipleQueryMetadata.Add(new FilterMetadata(new RawMetadata(raw)));
		}
		if (queryDto.Skip.HasValue)
		{
			query.Skip(queryDto.Skip.Value);
		}
		if (queryDto.Limit.HasValue)
		{
			query.Limit(queryDto.Limit.Value);
		}
		Compiler kataCompiler = GetKataCompiler(connectionItem.DatabaseType);
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = GetMetadataVisitor(query, connectionItem.DatabaseType);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		string text = kataCompiler.Compile(query).ToString();
		SqlKata.Query query2 = new SqlKata.Query().FromRaw("(" + text + ") AS " + methodWrapper.Quto(queryDto.DataSetAlias));
		ExpressionReplement expressionReplement = ExpressionReplement.Create(sqlType);
		foreach (DBTableField item2 in list)
		{
			string text2 = methodWrapper.Quto(queryDto.DataSetAlias) + "." + methodWrapper.Quto(item2.FieldName);
			if (expressionReplement.TranslationMethods.FunctionMapper.SqlType == SqlType.SqlServer)
			{
				text2 = expressionReplement.FunctionMapper.Cast(text2, DbType.String);
			}
			expressionReplement.SetColumns(new ExpressionReplementItem[1]
			{
				new ExpressionReplementItem(item2.Alias, text2)
			});
		}
		List<string> list2 = new List<string>();
		foreach (DimensionDto dimension in queryDto.Dimensions)
		{
			DBTableField fieldByAlias = GetFieldByAlias(list, dimension.FieldName);
			if (fieldByAlias == null)
			{
				throw new ArgumentException(dimension.FieldName);
			}
			string item = $"{methodWrapper.Quto(queryDto.DataSetAlias)}.{methodWrapper.Quto(fieldByAlias.FieldName)} AS {queryDto.DataSetAlias}_{fieldByAlias.FieldName}";
			list2.Add(item);
		}
		foreach (ForeignKeyDto foreignKey in queryDto.ForeignKeys)
		{
			_ = string.Empty;
			string text3;
			if (!string.IsNullOrEmpty(foreignKey.SourceFieldFunc))
			{
				try
				{
					text3 = expressionReplement.Interpreter.Eval(foreignKey.SourceFieldFunc)?.ToString();
				}
				catch (Exception)
				{
					text3 = foreignKey.SourceFieldFunc;
				}
			}
			else
			{
				text3 = methodWrapper.Quto(queryDto.DataSetAlias) + "." + methodWrapper.Quto(foreignKey.SourceField);
			}
			list2.Add(text3 + " as " + foreignKey.SourceAlias);
		}
		query2 = query2.SelectRaw(string.Join(",", list2));
		if (queryDto.SubLimit.HasValue)
		{
			query2 = query2.Limit(queryDto.SubLimit.Value);
		}
		string sql = kataCompiler.Compile(query2).ToString();
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		return await dynamicAccessor.ExecuteReader(sql, parameters, func).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<object?> QuerySingleAsync(string sql, IDictionary<string, object?> parameters, IDBDynamicAccessor dynamicAccessor)
	{
		List<IDictionary<string, object>> list = (await dynamicAccessor.QueryData(sql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return list.First().Values.First();
	}

	private SqlKata.Query CreateQuery(DBConnectionItem tableItem, DatabaseType databaseType, out IDictionary<string, object?> parameters)
	{
		if (tableItem.ItemType == DBConnectionItemType.DataTable)
		{
			parameters = new Dictionary<string, object>();
			return new SqlKata.Query(tableItem.MappingTableName);
		}
		SqlParser.Ast.Query? query = new Parser().ParseSql(tableItem.QuerySql).First().AsQuery();
		bool topSpecified = databaseType == DatabaseType.SqlServer;
		string text = SqlParserHelper.ToLimitSql(query, 0, topSpecified, out List<string> expressions);
		parameters = SqlParserHelper.CreateParameters(expressions, _expressionExecutor).GetAwaiter().GetResult();
		return new SqlKata.Query().FromRaw("(" + text + ") AS _t_");
	}

	private SqlKata.Query CreateQuery(DBConnectionItem tableItem, DatabaseType databaseType, string alias, out IDictionary<string, object?> parameters)
	{
		if (string.IsNullOrEmpty(alias))
		{
			alias = "_t_";
		}
		if (tableItem.ItemType == DBConnectionItemType.DataTable)
		{
			parameters = new Dictionary<string, object>();
			return new SqlKata.Query(tableItem.MappingTableName).As(alias);
		}
		SqlParser.Ast.Query? query = new Parser().ParseSql(tableItem.QuerySql).First().AsQuery();
		bool topSpecified = databaseType == DatabaseType.SqlServer;
		string text = SqlParserHelper.ToLimitSql(query, 0, topSpecified, out List<string> expressions);
		parameters = SqlParserHelper.CreateParameters(expressions, _expressionExecutor).GetAwaiter().GetResult();
		return new SqlKata.Query().FromRaw("(" + text + ") AS " + alias);
	}

	private SqlKata.Query CreateQuery(DBConnectionItem tableItem, DatabaseType databaseType, DiagramQueryDto queryDto, out IDictionary<string, object?> parameters)
	{
		SqlKata.Query query = CreateQuery(tableItem, databaseType, out IDictionary<string, object> parameters2);
		parameters = parameters2;
		List<DBTableField> fields = JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields);
		DefaultMetadataVisitor<DefaultQueryContext> metadataVisitor = GetMetadataVisitor(query, databaseType);
		IMethodWrapper methodWrapper = GetMethodWrapper(databaseType);
		MultipleQueryMetadata multipleQueryMetadata = new MultipleQueryMetadata();
		multipleQueryMetadata.Add(BuildFilterMetadata(queryDto.Filters, methodWrapper, fields, databaseType));
		if (!string.IsNullOrWhiteSpace(queryDto.WhereJson))
		{
			SqlType value = ToSqlType(databaseType);
			string jsonString = FixWhereJson(queryDto.WhereJson, fields);
			string raw = _aggregationQueryConditionConverter.GenerateQueryCondition(jsonString, null, value);
			multipleQueryMetadata.Add(new FilterMetadata(new RawMetadata(raw)));
		}
		BuildSelectMetadata(queryDto, multipleQueryMetadata);
		metadataVisitor.Visit(multipleQueryMetadata, metadataVisitor.CreateContext(multipleQueryMetadata));
		return query;
	}

	private async Task<long?> GetTotalAsync(SqlKata.Query query, Compiler compiler, IDBDynamicAccessor dynamicAccessor, DiagramQueryDto queryDto, IDictionary<string, object?> parameters)
	{
		if (!queryDto.Total)
		{
			return null;
		}
		if (queryDto.Limit.HasValue)
		{
			query = query.Limit(queryDto.Limit.Value);
		}
		SqlKata.Query query2;
		if (queryDto.NoDimensions || queryDto.Dimensions.Count == 0)
		{
			string text = compiler.Compile(query).ToString();
			query2 = new SqlKata.Query().FromRaw("(" + text + ") as _c").AsCount();
		}
		else
		{
			query = query.ClearComponent("select");
			query2 = new SqlKata.Query().From(query.SelectRaw("1 as c"), "_c").AsCount();
		}
		string querySql = compiler.Compile(query2).ToString();
		List<IDictionary<string, object>> list = (await dynamicAccessor.QueryData(querySql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return Convert.ToInt64(list.First().Values.First());
	}

	private SqlKata.Query BuildLimit(DiagramQueryDto queryDto, SqlKata.Query query)
	{
		if (queryDto.Limit.HasValue)
		{
			query = query.Limit(queryDto.Limit.Value);
		}
		if (queryDto.PageIndex.HasValue && queryDto.PageSize.HasValue)
		{
			query = query.Skip((queryDto.PageIndex.Value - 1) * queryDto.PageSize.Value);
			query = query.Limit(queryDto.PageSize.Value);
		}
		if (queryDto.Limit.HasValue && queryDto.PageSize.HasValue && queryDto.PageIndex.HasValue)
		{
			int? num = queryDto.PageSize * queryDto.PageIndex - queryDto.Limit;
			if (num > queryDto.PageSize)
			{
				query = query.Limit(0);
			}
			else if (num > 0)
			{
				query = query.Limit(queryDto.Limit.Value % queryDto.PageSize.Value);
			}
		}
		return query;
	}

	private void BuildSelectMetadata(DiagramQueryDto queryDto, MultipleQueryMetadata queryMetadata)
	{
		List<SortMetadata> list = new List<SortMetadata>();
		foreach (SortDto sort in queryDto.Sorts)
		{
			list.Add(ToSortMetadata(sort, queryDto));
		}
		List<IQueryMetadata> list2 = new List<IQueryMetadata>();
		List<IQueryMetadata> list3 = new List<IQueryMetadata>();
		List<ValueMetadata> list4 = queryDto.Dimensions.Select((DimensionDto x) => new ValueMetadata(x.FieldName, quto: true)).ToList();
		for (int num = 0; num < queryDto.Dimensions.Count; num++)
		{
			DimensionDto dimensionDto = queryDto.Dimensions[num];
			ValueMetadata valueMetadata = list4[num];
			string text = dimensionDto.ReplaceId;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = $"{"D"}{num}";
			}
			if (dimensionDto.Sort == SortType.AscendingDescending)
			{
				AddSortIfNotExists(list, new SortMetadata(SortMode.Desc, valueMetadata));
			}
			else if (dimensionDto.Sort == SortType.Ascending)
			{
				AddSortIfNotExists(list, new SortMetadata(SortMode.Asc, valueMetadata));
			}
			list3.Add(new AliasMetadata(new ValueMetadata(dimensionDto.FieldName, quto: true), text));
			list2.Add(valueMetadata);
		}
		if (list.Count > 0 && list2.Count > 0)
		{
			foreach (SortMetadata item in list)
			{
				if (item.Target is ValueMetadata && !list2.Contains(item.Target))
				{
					list2.Add(item.Target);
				}
			}
		}
		for (int num2 = 0; num2 < queryDto.Measures.Count; num2++)
		{
			MeasureDto measureDto = queryDto.Measures[num2];
			IQueryMetadata target = ToQueryMetadata(measureDto);
			list3.Add(new AliasMetadata(target, measureDto.ReplaceId));
			if (measureDto.Sort == SortType.AscendingDescending)
			{
				AddSortIfNotExists(list, new SortMetadata(SortMode.Desc, target));
			}
			else if (measureDto.Sort == SortType.Ascending)
			{
				AddSortIfNotExists(list, new SortMetadata(SortMode.Asc, target));
			}
		}
		queryMetadata.Add(new SelectMetadata(list3));
		if (list.Count > 0)
		{
			foreach (SortMetadata item2 in list)
			{
				queryMetadata.Add(item2);
			}
		}
		if (list2.Count > 0)
		{
			queryMetadata.Add(new GroupMetadata(list2));
		}
	}

	private FilterMetadata BuildFilterMetadata(List<FilterDto> filters, IMethodWrapper methodWrapper, List<DBTableField> fields, DatabaseType databaseType, string? alias = null)
	{
		FilterMetadata filterMetadata = new FilterMetadata();
		if (filters.Count == 0)
		{
			return filterMetadata;
		}
		bool flag = methodWrapper == DefaultMethodWrapper.PostgreSql;
		foreach (FilterDto filter in filters)
		{
			DBTableField? dBTableField = fields.FirstOrDefault((DBTableField x) => x.FieldName == filter.FieldName) ?? throw new ArgumentException(filter.FieldName);
			Type type = DbTypeConverter.GetClrType(databaseType: DatabaseTypeConvert(databaseType), dataType: dBTableField.FieldType);
			string text = ((alias == null) ? methodWrapper.Quto(filter.FieldName) : (methodWrapper.Quto(alias) + "." + methodWrapper.Quto(filter.FieldName)));
			if (filter.Control == OperatorType.Between || filter.Control == OperatorType.ReBetween)
			{
				BuildBetweenFilter(filter, type, text, filterMetadata, methodWrapper);
			}
			else if (filter.Control == OperatorType.Like)
			{
				if (!string.IsNullOrWhiteSpace(filter.Values[0]?.ToString()))
				{
					string text2 = text;
					if (flag)
					{
						text2 += "::VARCHAR";
					}
					filterMetadata.Add(new MethodMetadata("like", new RawMetadata(text2), new ValueMetadata($"%{filter.Values[0]}%")));
				}
			}
			else if (string.IsNullOrWhiteSpace(filter.Values[0]?.ToString()) && (filter.Control == OperatorType.Equal || filter.Control == OperatorType.NotEqual))
			{
				string raw = text + " IS " + ((filter.Control == OperatorType.Equal) ? "NULL" : "NOT NULL");
				filterMetadata.Add(new RawMetadata(raw));
			}
			else
			{
				IQueryMetadata queryMetadata = ToValueMetadata(methodWrapper, filter.Values[0], type);
				if (queryMetadata != null)
				{
					ExpressionType expressionType = filter.Control switch
					{
						OperatorType.Equal => ExpressionType.Equal, 
						OperatorType.NotEqual => ExpressionType.NotEqual, 
						OperatorType.GreaterThan => ExpressionType.GreaterThan, 
						OperatorType.GreaterThanOrEqual => ExpressionType.GreaterThanOrEqual, 
						OperatorType.LessThan => ExpressionType.LessThan, 
						OperatorType.LessThanOrEqual => ExpressionType.LessThanOrEqual, 
						_ => throw new NotSupportedException($"不支持的操作符：{filter.Control}"), 
					};
					filterMetadata.Add(new BinaryMetadata(new RawMetadata(text), expressionType, queryMetadata));
				}
			}
		}
		return filterMetadata;
	}

	private static void BuildBetweenFilter(FilterDto filter, Type type, string targetName, FilterMetadata filterMetadata, IMethodWrapper methodWrapper)
	{
		BinaryMetadata binaryMetadata = null;
		BinaryMetadata binaryMetadata2 = null;
		if (filter.Values[0] != null)
		{
			IQueryMetadata right = ToValueMetadata(methodWrapper, filter.Values[0], type);
			binaryMetadata = new BinaryMetadata(new RawMetadata(targetName), ExpressionType.GreaterThanOrEqual, right);
		}
		if (filter.Values[1] != null)
		{
			IQueryMetadata right2 = ToValueMetadata(methodWrapper, filter.Values[1], type);
			binaryMetadata2 = new BinaryMetadata(new RawMetadata(targetName), ExpressionType.LessThanOrEqual, right2);
		}
		if (filter.Control == OperatorType.ReBetween)
		{
			BinaryMetadata binaryMetadata3 = binaryMetadata2;
			binaryMetadata2 = binaryMetadata;
			binaryMetadata = binaryMetadata3;
		}
		if (binaryMetadata != null && binaryMetadata2 != null)
		{
			filterMetadata.Add(new BinaryMetadata(binaryMetadata, ExpressionType.AndAlso, binaryMetadata2));
		}
		else if (binaryMetadata != null || binaryMetadata2 != null)
		{
			filterMetadata.Add(binaryMetadata ?? binaryMetadata2);
		}
	}

	private static IQueryMetadata? ToValueMetadata(IMethodWrapper wrapper, object? input, Type? type)
	{
		if (type == null)
		{
			TypeCode typeCode = Convert.GetTypeCode(input);
			if (typeCode == TypeCode.String || typeCode == TypeCode.Object || typeCode == TypeCode.DateTime)
			{
				return new ValueMetadata(input?.ToString());
			}
			return new ValueMetadata(input);
		}
		if (type == typeof(string))
		{
			return new RawMetadata(WrapString(wrapper, wrapper.WrapValue(input?.ToString())));
		}
		if (type == typeof(DateTime) || type == typeof(DateTime?))
		{
			if (DateTime.TryParse(input?.ToString(), out var result))
			{
				return new ValueMetadata(result.ToString("yyyy-MM-dd HH:mm:ss.fff"));
			}
			return null;
		}
		if (type == typeof(decimal))
		{
			if (decimal.TryParse(input?.ToString(), out var result2))
			{
				return new ValueMetadata(result2);
			}
			return null;
		}
		return new ValueMetadata(input);
	}

	private static string WrapString(IMethodWrapper wrapper, string? val)
	{
		if (val == null)
		{
			return string.Empty;
		}
		if (wrapper == DefaultMethodWrapper.MySql)
		{
			val = val.Replace("\\", "\\\\");
		}
		val = val.Replace("\n", "\\n");
		if (val.Length > 2 && val.StartsWith('\'') && val.EndsWith('\''))
		{
			string text = val.Substring(1, val.Length - 2);
			val = "'" + text.Replace("'", "''") + "'";
		}
		return val;
	}

	private SqlType ToSqlType(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.SqlServer => SqlType.SqlServer, 
			DatabaseType.MySQL => SqlType.MySql, 
			DatabaseType.Sqlite => SqlType.SQLite, 
			DatabaseType.PostgreSql => SqlType.PostgreSql, 
			_ => throw new NotSupportedException($"不支持的数据库类型：{databaseType}"), 
		};
	}

	private IMethodWrapper GetMethodWrapper(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.SqlServer => (IMethodWrapper)DefaultMethodWrapper.SqlServer, 
			DatabaseType.MySQL => DefaultMethodWrapper.MySql, 
			DatabaseType.Sqlite => DefaultMethodWrapper.Sqlite, 
			DatabaseType.PostgreSql => DefaultMethodWrapper.PostgreSql, 
			_ => throw new NotSupportedException($"不支持的数据库类型：{databaseType}"), 
		};
	}

	private DefaultMetadataVisitor<DefaultQueryContext> GetMetadataVisitor(SqlKata.Query query, DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.SqlServer => (DefaultMetadataVisitor<DefaultQueryContext>)KataMetadataVisitor.SqlServer(query), 
			DatabaseType.MySQL => KataMetadataVisitor.Mysql(query), 
			DatabaseType.Sqlite => KataMetadataVisitor.Sqlite(query), 
			DatabaseType.PostgreSql => KataMetadataVisitor.PostgrSql(query), 
			_ => throw new NotSupportedException($"不支持的数据库类型：{databaseType}"), 
		};
	}

	private Compiler GetKataCompiler(DatabaseType databaseType)
	{
		return databaseType switch
		{
			DatabaseType.SqlServer => (Compiler)new SqlServerCompiler(), 
			DatabaseType.MySQL => new MySqlCompiler(), 
			DatabaseType.Sqlite => new SqliteCompiler(), 
			DatabaseType.PostgreSql => new PostgresCompiler(), 
			_ => throw new NotSupportedException($"不支持的数据库类型：{databaseType}"), 
		};
	}

	private async Task<string> FixSql(string sql, ConnectionItem connectionItem, DBConnectionItem tableItem, IDictionary<string, object?> parameters)
	{
		if (tableItem.ItemType == DBConnectionItemType.DataQuery)
		{
			SqlParser.Ast.Query query = new Parser().ParseSql(tableItem.QuerySql).First().AsQuery();
			bool topSpecified = connectionItem.DatabaseType == DatabaseType.SqlServer;
			string subSql = SqlParserHelper.ToLimitSql(query, 0, topSpecified, out List<string> expressions);
			foreach (KeyValuePair<string, object> item in await SqlParserHelper.CreateParameters(expressions, _expressionExecutor).ConfigureAwait(continueOnCapturedContext: false))
			{
				parameters[item.Key] = item.Value;
			}
			sql = sql.Replace("`_$TABLE$_`", "(" + subSql + ") as _t_ ");
		}
		else
		{
			sql = sql.Replace("_$TABLE$_", tableItem.MappingTableName);
		}
		sql = sql.Replace(", MAX(`记录时间`) AS `记录时间`", "");
		sql = sql.Replace("ORDER BY MAX(`记录时间`) DESC", "");
		sql = sql.Replace("as _t_  AS", "AS");
		foreach (DBTableField item2 in JsonSerializer.Deserialize<List<DBTableField>>(tableItem.TableFields))
		{
			if (item2.Alias != item2.FieldName)
			{
				sql = sql.Replace("`" + item2.Alias + "`", "`" + item2.FieldName + "`");
			}
		}
		return sql;
	}

	private DBTableField? GetFieldByName(List<DBTableField> fields, string name)
	{
		return fields.FirstOrDefault((DBTableField x) => x.FieldName == name);
	}

	private DBTableField? GetFieldByAlias(List<DBTableField> fields, string alias)
	{
		return fields.FirstOrDefault((DBTableField x) => x.Alias == alias);
	}

	private string FixWhereJson(string whereJson, List<DBTableField> fields)
	{
		if (string.IsNullOrWhiteSpace(whereJson))
		{
			return string.Empty;
		}
		JsonArray jsonArray = JsonNode.Parse(whereJson).AsArray();
		foreach (JsonNode item in jsonArray)
		{
			JsonArray jsonArray2 = item.AsArray();
			if (jsonArray2.Count != 0)
			{
				string value = jsonArray2[0].GetValue<string>();
				DBTableField fieldByAlias = GetFieldByAlias(fields, value);
				if (fieldByAlias != null)
				{
					jsonArray2[0] = fieldByAlias.FieldName;
				}
			}
		}
		return jsonArray.ToString();
	}

	private static IQueryMetadata ToQueryMetadata(MeasureDto measure)
	{
		IQueryMetadata queryMetadata = new ValueMetadata(measure.FieldName, quto: true);
		switch (measure.Mode)
		{
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.Avg:
			queryMetadata = new MethodMetadata("avg", queryMetadata);
			break;
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.Min:
			queryMetadata = new MethodMetadata("min", queryMetadata);
			break;
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.Max:
			queryMetadata = new MethodMetadata("max", queryMetadata);
			break;
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.Sum:
			queryMetadata = new MethodMetadata("sum", queryMetadata);
			break;
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.Count:
			queryMetadata = new MethodMetadata("count", queryMetadata);
			break;
		case CMS.Unit.Connection.Models.Enums.DiagramQueries.AggregationMode.DistinctCount:
			queryMetadata = new MethodMetadata("distinctcount", queryMetadata);
			break;
		}
		return queryMetadata;
	}

	private static SortMetadata ToSortMetadata(SortDto sort, DiagramQueryDto queryDto)
	{
		SortMode sortMode = ((sort.Sort == SortType.AscendingDescending) ? SortMode.Desc : SortMode.Asc);
		MeasureDto measureDto = queryDto.Measures.FirstOrDefault((MeasureDto x) => x.FieldName == sort.FieldName);
		if (measureDto != null)
		{
			return new SortMetadata(sortMode, ToQueryMetadata(measureDto));
		}
		return new SortMetadata(sortMode, new ValueMetadata(sort.FieldName, quto: true));
	}

	private static void AddSortIfNotExists(List<SortMetadata> sorts, SortMetadata sortMetadata)
	{
		if (!sorts.Any((SortMetadata x) => x.Target.Equals(sortMetadata.Target)))
		{
			sorts.Add(sortMetadata);
		}
	}
}
