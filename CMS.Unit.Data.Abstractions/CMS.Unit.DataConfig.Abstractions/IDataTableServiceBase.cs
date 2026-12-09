using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using SqlKata;
using SqlKata.Execution;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IDataTableServiceBase
{
	Task<int> DataInsertAsync(Guid tableId, IDictionary<string, object?> data);

	Task<int> DataInsertAsync(Guid tableId, List<string> columns, List<List<object?>> dataList);

	Task<int> DataUpdateAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, IDictionary<string, object?> dataList);

	Task<int> DataDeleteAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions);

	Task<IEnumerable<IDictionary<string, object?>>> DataQueryAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, string? orderByRaw = null, int limit = 10000);

	Task<IDictionary<string, object?>?> DataQuerySingleAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, string? orderByRaw = null);

	[Obsolete("使用GetQueryFactoryAsync()")]
	Task<Query> GetQueryAsync();

	Task<QueryFactory> GetQueryFactoryAsync();

	IMethodWrapper GetMethodWrapper();
}
