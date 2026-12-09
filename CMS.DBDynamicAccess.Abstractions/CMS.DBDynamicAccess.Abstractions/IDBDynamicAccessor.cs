using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using CMS.DBDynamicAccess.Abstractions.Models;

namespace CMS.DBDynamicAccess.Abstractions;

public interface IDBDynamicAccessor : IDisposable
{
	Task<string> ViewCreate(string businessIdentification, string sql);

	Task DBSetsAdd(List<DBSetsAddModel> entitySets);

	Task AddRange(params object[] entities);

	Task BatchInsert(string tableName, List<IDictionary<string, object?>> datas, string schema = "");

	Task UpdateRange(params object[] entities);

	Task RemoveRange(params object[] entities);

	Task<List<string>> DBTablesGet(string dbName, string schema = "");

	Task<List<TableFieldModel>> TableFieldsGet(string dbName, string tableName, string schema = "public");

	Task<List<TableFieldModel>> TableFieldsGetBySql(string querySql, IDictionary<string, object?>? parameters = null);

	Task<IEnumerable<IDictionary<string, object?>>> QueryData(string querySql, IDictionary<string, object?> parameters);

	Task<object> ExecuteReader(string querySql, IDictionary<string, object?> parameters, Func<IDataReader, object> func);

	Task<IQueryable<object>> DbSetGet(string businessIdentification, string entityClassName);

	Task<Type?> DbSetTypeGet(string businessIdentification, string entityClassName);

	Task<List<IDictionary<string, object?>>> DataAdaptConvert(List<TableFieldModel> fields, List<IDictionary<string, object?>> datas);

	Task<bool> CheckDatabaseExists(string dbName);
}
