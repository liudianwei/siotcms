using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.ConfigDb;
using CMS.DBDynamicAccess.Abstractions;
using CMS.DBDynamicAccess.Abstractions.Helpers;
using CMS.DBDynamicAccess.Abstractions.Models;
using CMS.DataPersistence.Data;
using CMS.Framework.Exceptions;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Utils;
using CMS.Unit.RuntimeValue.Abstractions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SqlParser;
using SqlParser.Ast;

namespace CMS.Unit.Connection.Services;

public class DBConnectionItemService : IDBConnectionItemService
{
	private readonly ILogger _logger;

	private readonly ConfigDbContext _configDbContext;

	private readonly IDBDynamicAccessorFactory _dynamicAccessorFactory;

	private readonly IProjectConnectionStringProvider _projectConnectionStringProvider;

	private readonly IExpressionExecutor _expressionExecutor;

	private readonly ILanguageRoot _languageRoot;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	public DBConnectionItemService(ILogger<DBConnectionItemService> logger, ConfigDbContext configDbContext, IDBDynamicAccessorFactory dynamicAccessorFactory, IProjectConnectionStringProvider projectConnectionStringProvider, IExpressionExecutor expressionExecutor, ILanguageRoot languageRoot, IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor)
	{
		_logger = logger;
		_configDbContext = configDbContext;
		_dynamicAccessorFactory = dynamicAccessorFactory;
		_projectConnectionStringProvider = projectConnectionStringProvider;
		_dataRuntimeConfig = dataRuntimeConfig;
		_projectAccessor = projectAccessor;
		_expressionExecutor = expressionExecutor;
		_languageRoot = languageRoot;
	}

	public async Task<List<DBConnectionItemDto>> ItemAdd(DBConnectionItemAddIDto inDto)
	{
		ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FirstOrDefaultAsync((ConnectionItem a) => a.Id == inDto.ConnectionItemId && a.Name == "默认工程project库").ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem != null)
		{
			using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
			if (!(await dynamicAccessor.CheckDatabaseExists(connectionItem.Database).ConfigureAwait(continueOnCapturedContext: false)))
			{
				throw new Exception(_languageRoot["Connection:Exceptions:DbNotExist", Array.Empty<object>()]);
			}
		}
		List<DBConnectionItem> source = await _configDbContext.DBConnectionItems.Where((DBConnectionItem a) => a.ConnectionItemId == inDto.ConnectionItemId).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		Random random = new Random();
		List<DBConnectionItemDto> dtos = new List<DBConnectionItemDto>();
		List<DBConnectionItem> t_entities = new List<DBConnectionItem>();
		if (inDto.ItemType == DBConnectionItemType.DataTable)
		{
			foreach (string item in inDto.TableNames)
			{
				DBConnectionItem dBConnectionItem = new DBConnectionItem();
				dBConnectionItem.ConnectionItemId = inDto.ConnectionItemId;
				dBConnectionItem.Name = ((source.FirstOrDefault((DBConnectionItem a) => a.Name == item) == null) ? item : (item + "-" + random.Next(1000, 10000)));
				dBConnectionItem.MappingTableName = item;
				dBConnectionItem.ItemType = inDto.ItemType;
				dBConnectionItem.DBOperatMode = DBOperatMode.DynamicEntity;
				_configDbContext.Add(dBConnectionItem);
				t_entities.Add(dBConnectionItem);
			}
		}
		else
		{
			if (source.FirstOrDefault((DBConnectionItem a) => a.Name == inDto.Name) != null)
			{
				throw new CMSArgumentException(_languageRoot["Connection:Exceptions:NameAlreadyExist", Array.Empty<object>()]);
			}
			DBConnectionItem dBConnectionItem2 = new DBConnectionItem();
			dBConnectionItem2.ConnectionItemId = inDto.ConnectionItemId;
			dBConnectionItem2.Name = inDto.Name;
			dBConnectionItem2.ItemType = inDto.ItemType;
			_configDbContext.Add(dBConnectionItem2);
			t_entities.Add(dBConnectionItem2);
		}
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		foreach (DBConnectionItem item2 in t_entities)
		{
			DBConnectionItemDto dBConnectionItemDto = item2.Adapt<DBConnectionItemDto>();
			dBConnectionItemDto.NodeType = ((dBConnectionItemDto.ItemType == DBConnectionItemType.DataTable) ? 50 : 51);
			dtos.Add(dBConnectionItemDto);
		}
		return dtos;
	}

	public async Task<DBConnectionItemPreviewODto> ItemPreview(DBConnectionItemPreviewIDto inDto)
	{
		DBConnectionItemPreviewODto outDto = new DBConnectionItemPreviewODto();
		ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FindAsync(inDto.ConnectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:InterconnectionItemNotExist", Array.Empty<object>()]);
		}
		ServiceHelper.FixDatabaseType(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig);
		if (inDto.ItemType == DBConnectionItemType.DataQuery)
		{
			return await ItemPreview(connectionItem, inDto.QuerySql, inDto.Limited).ConfigureAwait(continueOnCapturedContext: false);
		}
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		List<TableFieldModel> tableFields = await dynamicAccessor.TableFieldsGet(connectionItem.Database, inDto.DatabaseTableName).ConfigureAwait(continueOnCapturedContext: false);
		Dictionary<string, Type> entityProperties = tableFields.ToDictionary((TableFieldModel a) => a.ColumnName, (TableFieldModel b) => DbTypeConverter.GetClrType(b.DataType, DatabaseTypeConvert(connectionItem.DatabaseType)));
		List<DBSetsAddModel> list = new List<DBSetsAddModel>();
		string businessIdentification = inDto.ConnectionItemId + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		list.Add(new DBSetsAddModel
		{
			BusinessIdentification = businessIdentification,
			EntityClassName = inDto.DatabaseTableName,
			EntityProperties = entityProperties,
			PrimaryKey = ((tableFields.FirstOrDefault((TableFieldModel a) => a.IsPrimaryKey) == null) ? string.Empty : tableFields.FirstOrDefault((TableFieldModel a) => a.IsPrimaryKey).ColumnName)
		});
		await dynamicAccessor.DBSetsAdd(list).ConfigureAwait(continueOnCapturedContext: false);
		List<object> list2 = await (await dynamicAccessor.DbSetGet(businessIdentification, inDto.DatabaseTableName).ConfigureAwait(continueOnCapturedContext: false)).Take(inDto.Limited).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		outDto.Headers.AddRange(tableFields.Select((TableFieldModel a) => a.ColumnName).ToList());
		if (list2.Count > 0)
		{
			string json = JsonSerializer.Serialize(list2);
			List<IDictionary<string, object?>> dataDic = JsonSerializer.Deserialize<List<IDictionary<string, object>>>(json);
			await dynamicAccessor.DataAdaptConvert(tableFields, dataDic).ConfigureAwait(continueOnCapturedContext: false);
			outDto.Data.AddRange(dataDic);
		}
		return outDto;
	}

	public async Task StatusSet(long id, StatusType statusType, bool isParentNode = false)
	{
		if (isParentNode)
		{
			List<DBConnectionItem> list = await _configDbContext.DBConnectionItems.Where((DBConnectionItem a) => a.ConnectionItemId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			foreach (DBConnectionItem item in list)
			{
				item.Status = statusType;
			}
			_configDbContext.UpdateRange(list);
		}
		else
		{
			DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			dBConnectionItem.Status = statusType;
			_configDbContext.Update(dBConnectionItem);
		}
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task ItemNameUpdate(ItemNameUpdateIDto inDto)
	{
		DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FirstOrDefaultAsync((DBConnectionItem a) => a.Id == inDto.ItemId || a.Name == inDto.ItemName).ConfigureAwait(continueOnCapturedContext: false);
		if (dBConnectionItem != null && dBConnectionItem.Id != inDto.ItemId)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:NameAlreadyExist", Array.Empty<object>()]);
		}
		dBConnectionItem.Name = inDto.ItemName;
		_configDbContext.Update(dBConnectionItem);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<DBConnectionItemDto> ItemCopy(long itemId, string ItemName)
	{
		DBConnectionItem copyEntity = (await _configDbContext.DBConnectionItems.FindAsync(itemId).ConfigureAwait(continueOnCapturedContext: false)).Adapt<DBConnectionItem>();
		copyEntity.Id = 0L;
		copyEntity.Name = ItemName;
		_configDbContext.Add(copyEntity);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
		DBConnectionItemDto dBConnectionItemDto = copyEntity.Adapt<DBConnectionItemDto>();
		dBConnectionItemDto.NodeType = ((dBConnectionItemDto.ItemType == DBConnectionItemType.DataTable) ? 50 : 51);
		return dBConnectionItemDto;
	}

	public async Task Delete(long id, bool isParentNode = false)
	{
		if (isParentNode)
		{
			ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			List<DBConnectionItem> entities = await _configDbContext.DBConnectionItems.Where((DBConnectionItem a) => a.ConnectionItemId == id).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			_configDbContext.Remove(connectionItem);
			_configDbContext.RemoveRange(entities);
		}
		else
		{
			DBConnectionItem entity = await _configDbContext.DBConnectionItems.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
			_configDbContext.Remove(entity);
		}
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task FieldConfigSave(FieldConfigInfoDto inDto)
	{
		DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FindAsync(inDto.ItemId).ConfigureAwait(continueOnCapturedContext: false);
		List<DBTableField> list = new List<DBTableField>();
		int num = 1;
		foreach (FieldConfigDto fieldConfig in inDto.FieldConfigs)
		{
			DBTableField dBTableField = new DBTableField();
			dBTableField.FieldName = fieldConfig.MappingFieldName;
			dBTableField.Alias = fieldConfig.FieldName;
			dBTableField.FieldType = fieldConfig.MappingFieldType;
			dBTableField.IsPrimaryKey = fieldConfig.IsPrimaryKey;
			dBTableField.Sort = num;
			list.Add(dBTableField);
			num++;
		}
		dBConnectionItem.TableFields = JsonSerializer.Serialize(list);
		dBConnectionItem.UpdateTime = DateTime.Now;
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<string>> TableNamesGet(long connectionItemId)
	{
		ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:InterconnectionItemNotExist", Array.Empty<object>()]);
		}
		IDBDynamicAccessor dynamicAccessor = null;
		if (connectionItem != null)
		{
			dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
			if (!(await dynamicAccessor.CheckDatabaseExists(connectionItem.Database).ConfigureAwait(continueOnCapturedContext: false)))
			{
				throw new Exception(_languageRoot["Connection:Exceptions:DbNotExist", Array.Empty<object>()]);
			}
		}
		if (dynamicAccessor == null)
		{
			dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (connectionItem.Database == "默认工程project库" && !(await dynamicAccessor.CheckDatabaseExists(connectionItem.Database).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw new Exception(_languageRoot["Connection:Exceptions:DbNotExist", Array.Empty<object>()]);
		}
		new List<string>();
		List<string> result;
		try
		{
			result = await dynamicAccessor.DBTablesGet(connectionItem.Database).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			dynamicAccessor.Dispose();
			throw new Exception("数据库连接失败!");
		}
		dynamicAccessor.Dispose();
		return result;
	}

	public async Task<FieldConfigInfoDto> TableFieldsGet(long itemId)
	{
		var anon = (await (from a in _configDbContext.ConnectionItems
			join b in _configDbContext.DBConnectionItems on a.Id equals b.ConnectionItemId
			where b.Id == itemId
			select new
			{
				ConnectionItem = a,
				DBConnectionItem = b
			}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault() ?? throw new CMSArgumentException(_languageRoot["Connection:Exceptions:ItemNotExist", Array.Empty<object>()]);
		FieldConfigInfoDto fieldConfigInfoDto = new FieldConfigInfoDto
		{
			ItemId = itemId
		};
		foreach (DBTableField item in (from a in JsonSerializer.Deserialize<List<DBTableField>>(anon.DBConnectionItem.TableFields)
			orderby a.Sort
			select a).ToList())
		{
			FieldConfigDto fieldConfigDto = new FieldConfigDto();
			fieldConfigDto.FieldName = item.Alias;
			fieldConfigDto.MappingFieldName = item.FieldName;
			fieldConfigDto.MappingFieldType = item.FieldType;
			fieldConfigDto.IsPrimaryKey = item.IsPrimaryKey;
			fieldConfigDto.Sort = item.Sort;
			fieldConfigInfoDto.FieldConfigs.Add(fieldConfigDto);
		}
		return fieldConfigInfoDto;
	}

	public async Task<FieldConfigInfoDto> MappingTableFieldsGet(long itemId)
	{
		var result = (await (from a in _configDbContext.ConnectionItems
			join b in _configDbContext.DBConnectionItems on a.Id equals b.ConnectionItemId
			where b.Id == itemId
			select new
			{
				ConnectionItem = a,
				DBConnectionItem = b
			}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault();
		if (result == null)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:ItemNotExist", Array.Empty<object>()]);
		}
		List<TableFieldModel> list = await (await DbDynamicAccessorGet(result.ConnectionItem).ConfigureAwait(continueOnCapturedContext: false)).TableFieldsGet(result.ConnectionItem.Database, result.DBConnectionItem.MappingTableName).ConfigureAwait(continueOnCapturedContext: false);
		FieldConfigInfoDto fieldConfigInfoDto = new FieldConfigInfoDto
		{
			ItemId = itemId
		};
		foreach (TableFieldModel item in list)
		{
			FieldConfigDto fieldConfigDto = new FieldConfigDto();
			fieldConfigDto.FieldName = item.ColumnName;
			fieldConfigDto.MappingFieldName = item.ColumnName;
			fieldConfigDto.MappingFieldType = item.DataType;
			fieldConfigDto.IsPrimaryKey = item.IsPrimaryKey;
			fieldConfigInfoDto.FieldConfigs.Add(fieldConfigDto);
		}
		return fieldConfigInfoDto;
	}

	public async Task<IEnumerable<FieldConfigDto>> TableFieldsGet(long connectionItemId, string tableName)
	{
		ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FindAsync(connectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:InterconnectionItemNotExist", Array.Empty<object>()]);
		}
		return (await (await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false)).TableFieldsGet(connectionItem.Database, tableName).ConfigureAwait(continueOnCapturedContext: false)).Select((TableFieldModel a) => new FieldConfigDto
		{
			FieldName = a.ColumnName,
			MappingFieldName = a.ColumnName,
			MappingFieldType = a.DataType
		});
	}

	public async Task<List<IDictionary<string, object?>>> DatatableDataGet(long itemId, int count)
	{
		var result = (await (from a in _configDbContext.ConnectionItems
			join b in _configDbContext.DBConnectionItems on a.Id equals b.ConnectionItemId
			where b.Id == itemId
			select new
			{
				ConnectionItem = a,
				DBConnectionItem = b
			}).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault();
		if (result == null)
		{
			throw new CMSArgumentException(_languageRoot["Connection:Exceptions:ItemNotExist", Array.Empty<object>()]);
		}
		ConnectionItem connectionItem = result.ConnectionItem;
		ServiceHelper.FixDatabaseType(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig);
		DBConnectionItem dBConnectionItem = result.DBConnectionItem;
		if (dBConnectionItem.ItemType == DBConnectionItemType.DataQuery)
		{
			return await GetQueryData(connectionItem, dBConnectionItem, count).ConfigureAwait(continueOnCapturedContext: false);
		}
		List<DBTableField> tableFields = JsonSerializer.Deserialize<List<DBTableField>>(result.DBConnectionItem.TableFields);
		if (tableFields.Count > 0)
		{
			IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
			Dictionary<string, Type> entityProperties = tableFields.ToDictionary((DBTableField a) => a.FieldName, (DBTableField b) => DbTypeConverter.GetClrType(b.FieldType, DatabaseTypeConvert(result.ConnectionItem.DatabaseType)));
			List<DBSetsAddModel> list = new List<DBSetsAddModel>();
			string businessIdentification = ServiceHelper.BusinessIdentificationGet(result.DBConnectionItem);
			list.Add(new DBSetsAddModel
			{
				BusinessIdentification = businessIdentification,
				EntityClassName = result.DBConnectionItem.MappingTableName,
				EntityProperties = entityProperties,
				AttributeBuilders = ServiceHelper.ResolveAttributes(tableFields),
				PrimaryKey = ((tableFields.FirstOrDefault((DBTableField a) => a.IsPrimaryKey) == null) ? string.Empty : tableFields.FirstOrDefault((DBTableField a) => a.IsPrimaryKey).FieldName)
			});
			await dynamicAccessor.DBSetsAdd(list).ConfigureAwait(continueOnCapturedContext: false);
			List<object> list2 = await (await dynamicAccessor.DbSetGet(businessIdentification, result.DBConnectionItem.MappingTableName).ConfigureAwait(continueOnCapturedContext: false)).Take(count).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (list2.Count > 0)
			{
				List<IDictionary<string, object>> datas = JsonSerializer.Deserialize<List<IDictionary<string, object>>>(JsonSerializer.Serialize(list2));
				List<TableFieldModel> fields = DBTableFieldToTableFieldModel(tableFields);
				return await dynamicAccessor.DataAdaptConvert(fields, datas).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return new List<IDictionary<string, object>>();
	}

	public async Task<List<DBConnectionItemDto>> GetAll()
	{
		List<DBConnectionItemDto> dtos = new List<DBConnectionItemDto>();
		foreach (DBConnectionItem item in await _configDbContext.DBConnectionItems.ToListAsync().ConfigureAwait(continueOnCapturedContext: false))
		{
			DBConnectionItemDto dBConnectionItemDto = new DBConnectionItemDto();
			dBConnectionItemDto.Id = item.Id;
			dBConnectionItemDto.Name = item.Name;
			dBConnectionItemDto.ConnectionItemId = item.ConnectionItemId;
			dBConnectionItemDto.ItemType = item.ItemType;
			dBConnectionItemDto.MappingTableName = item.MappingTableName;
			dBConnectionItemDto.Status = item.Status;
			dtos.Add(dBConnectionItemDto);
		}
		return dtos;
	}

	public async Task<DBConnectionItemDto> GetById(long itemId)
	{
		DBConnectionItemDto dBConnectionItemDto = (await _configDbContext.DBConnectionItems.FindAsync(itemId).ConfigureAwait(continueOnCapturedContext: false)).Adapt<DBConnectionItemDto>();
		dBConnectionItemDto.NodeType = ((dBConnectionItemDto.ItemType == DBConnectionItemType.DataTable) ? 50 : 51);
		return dBConnectionItemDto;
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
			_ => throw new CMSArgumentException(string.Format(_languageRoot["Connection:Exceptions:DbNotSupport", Array.Empty<object>()], databaseType.ToString())), 
		};
	}

	private List<TableFieldModel> DBTableFieldToTableFieldModel(List<DBTableField> tableFields)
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

	public async Task ItemSqlUpdate(ItemSqlUpdateIDto inDto)
	{
		if (string.IsNullOrWhiteSpace(inDto.QuerySql))
		{
			throw new CMSArgumentException("SQL语句不能为空");
		}
		Sequence<Statement> ast;
		try
		{
			ast = new Parser().ParseSql(inDto.QuerySql);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "SQL语句错误: {Sql}", inDto.QuerySql);
			throw new CMSArgumentException("SQL语句错误");
		}
		Query query = ValidateSelectSql(ast);
		DBConnectionItem entity = await _configDbContext.DBConnectionItems.FindAsync(inDto.ItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (entity == null)
		{
			throw new CMSArgumentException("数据查询不存在");
		}
		if (entity.ItemType != DBConnectionItemType.DataQuery)
		{
			throw new CMSArgumentException("当前项目不是数据查询");
		}
		ConnectionItem connectionItem = await _configDbContext.ConnectionItems.FindAsync(entity.ConnectionItemId).ConfigureAwait(continueOnCapturedContext: false);
		if (connectionItem == null)
		{
			throw new CMSArgumentException("互联项不存在");
		}
		ServiceHelper.FixDatabaseType(connectionItem, _projectConnectionStringProvider, _dataRuntimeConfig);
		using IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		DBConnectionItem dBConnectionItem = entity;
		dBConnectionItem.TableFields = await GenerateFields(dynamicAccessor, connectionItem, query).ConfigureAwait(continueOnCapturedContext: false);
		entity.QuerySql = inDto.QuerySql;
		entity.UpdateTime = DateTime.Now;
		_configDbContext.Update(entity);
		await _configDbContext.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<string> GenerateFields(IDBDynamicAccessor dynamicAccessor, ConnectionItem connectionItem, Query query)
	{
		bool topSpecified = connectionItem.DatabaseType == DatabaseType.SqlServer;
		string limitSql = SqlParserHelper.ToLimitSql(query, 1, topSpecified, out List<string> expressions);
		List<TableFieldModel> source = await dynamicAccessor.TableFieldsGetBySql(limitSql, await SqlParserHelper.CreateParameters(expressions, _expressionExecutor).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
		if ((from f in source
			select f.ColumnName into f
			group f by f into g
			where g.Count() > 1
			select g).ToList().Count > 0)
		{
			throw new CMSArgumentException("字段名重复");
		}
		return JsonSerializer.Serialize(source.Select(ToDbTableField).ToList());
	}

	private DBTableField ToDbTableField(TableFieldModel model)
	{
		return new DBTableField
		{
			FieldName = model.ColumnName,
			FieldType = model.DataType,
			Alias = model.ColumnName
		};
	}

	private async Task<List<IDictionary<string, object?>>> GetQueryData(ConnectionItem connectionItem, DBConnectionItem dbItem, int limit)
	{
		if (string.IsNullOrWhiteSpace(dbItem.QuerySql))
		{
			return new List<IDictionary<string, object>>();
		}
		Sequence<Statement> ast = new Parser().ParseSql(dbItem.QuerySql);
		Query query = ValidateSelectSql(ast);
		bool topSpecified = connectionItem.DatabaseType == DatabaseType.SqlServer;
		string limitSql = SqlParserHelper.ToLimitSql(query, limit, topSpecified, out List<string> expressions);
		IDictionary<string, object?> parameters = await SqlParserHelper.CreateParameters(expressions, _expressionExecutor).ConfigureAwait(continueOnCapturedContext: false);
		IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		List<IDictionary<string, object>> list = (await dynamicAccessor.QueryData(limitSql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList();
		if (list.Count == 0)
		{
			return list;
		}
		List<DBTableField> tableFields = JsonSerializer.Deserialize<List<DBTableField>>(dbItem.TableFields);
		List<TableFieldModel> fields = DBTableFieldToTableFieldModel(tableFields);
		return await dynamicAccessor.DataAdaptConvert(fields, list).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<DBConnectionItemPreviewODto> ItemPreview(ConnectionItem connectionItem, string querySql, int limit)
	{
		if (string.IsNullOrWhiteSpace(querySql))
		{
			throw new CMSArgumentException("SQL语句不能为空");
		}
		DBConnectionItemPreviewODto result = new DBConnectionItemPreviewODto();
		Sequence<Statement> ast;
		try
		{
			ast = new Parser().ParseSql(querySql);
		}
		catch (Exception)
		{
			throw new CMSArgumentException("SQL语句错误");
		}
		Query query = ValidateSelectSql(ast);
		IDBDynamicAccessor dynamicAccessor = await DbDynamicAccessorGet(connectionItem).ConfigureAwait(continueOnCapturedContext: false);
		bool topSpecified = connectionItem.DatabaseType == DatabaseType.SqlServer;
		string limitSql = SqlParserHelper.ToLimitSql(query, limit, topSpecified, out List<string> expressions);
		IDictionary<string, object?> parameters = await SqlParserHelper.CreateParameters(expressions, _expressionExecutor).ConfigureAwait(continueOnCapturedContext: false);
		List<TableFieldModel> fields = await dynamicAccessor.TableFieldsGetBySql(limitSql, parameters).ConfigureAwait(continueOnCapturedContext: false);
		foreach (TableFieldModel item in fields)
		{
			result.Headers.Add(item.ColumnName);
		}
		List<IDictionary<string, object>> list = (result.Data = (await dynamicAccessor.QueryData(limitSql, parameters).ConfigureAwait(continueOnCapturedContext: false)).ToList());
		if (list.Count > 0)
		{
			DBConnectionItemPreviewODto dBConnectionItemPreviewODto = result;
			dBConnectionItemPreviewODto.Data = await dynamicAccessor.DataAdaptConvert(fields, list).ConfigureAwait(continueOnCapturedContext: false);
		}
		return result;
	}

	private Query ValidateSelectSql(Sequence<Statement> ast)
	{
		if (ast.Count > 1)
		{
			throw new CMSArgumentException("只支持一个SQL语句");
		}
		Statement statement = ast.First();
		if (!(statement is Statement.Select))
		{
			throw new CMSArgumentException("只支持SELECT语句");
		}
		return statement.AsQuery();
	}
}
