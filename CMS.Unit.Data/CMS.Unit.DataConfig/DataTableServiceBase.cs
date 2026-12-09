using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Stock.Querying;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Abstractions;
using SqlKata;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.Unit.DataConfig;

public abstract class DataTableServiceBase : IDataTableServiceBase
{
	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	private readonly PubSubClient _pubSubClient;

	public DataTableServiceBase(IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor, PubSubClient pubSubClient)
	{
		_dataRuntimeConfig = dataRuntimeConfig;
		_projectAccessor = projectAccessor;
		_pubSubClient = pubSubClient;
	}

	public async Task<int> DataInsertAsync(Guid tableId, IDictionary<string, object?> data)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		int result = await queryFactory.Query(tableId.ToString()).InsertAsync(data);
		PushChanged(tableId);
		return result;
	}

	public async Task<int> DataInsertAsync(Guid tableId, List<string> columns, List<List<object?>> dataList)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		int result = await queryFactory.Query(tableId.ToString()).InsertAsync(columns, dataList);
		PushChanged(tableId);
		return result;
	}

	public async Task<int> DataUpdateAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, IDictionary<string, object?> dataList)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		int result = await (await BuildQuery(queryFactory, tableId, conditions)).UpdateAsync(dataList);
		PushChanged(tableId);
		return result;
	}

	public async Task<int> DataDeleteAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		int result = await (await BuildQuery(queryFactory, tableId, conditions)).DeleteAsync();
		PushChanged(tableId);
		return result;
	}

	public async Task<IEnumerable<IDictionary<string, object?>>> DataQueryAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, string? orderByRaw = null, int limit = 10000)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		Query query = await BuildQuery(queryFactory, tableId, conditions);
		if (!string.IsNullOrWhiteSpace(orderByRaw))
		{
			query.OrderByRaw(orderByRaw);
		}
		query.Limit(limit);
		return (await query.GetAsync()).Select((dynamic t) => t as IDictionary<string, object>);
	}

	public async Task<IDictionary<string, object?>?> DataQuerySingleAsync(Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions, string? orderByRaw = null)
	{
		using QueryFactory queryFactory = await CreateQueryFactory();
		Query query = await BuildQuery(queryFactory, tableId, conditions);
		if (!string.IsNullOrWhiteSpace(orderByRaw))
		{
			query.OrderByRaw(orderByRaw);
		}
		dynamic val = await query.FirstOrDefaultAsync();
		if (val == null)
		{
			return null;
		}
		return val as IDictionary<string, object>;
	}

	public Task<Query> GetQueryAsync()
	{
		throw new NotSupportedException();
	}

	public async Task<QueryFactory> GetQueryFactoryAsync()
	{
		return await CreateQueryFactory();
	}

	public IMethodWrapper GetMethodWrapper()
	{
		return _dataRuntimeConfig.GetMethodWrapper();
	}

	private async Task<QueryFactory> CreateQueryFactory()
	{
		IDataSourceProvider dataRuntimeProvider = _dataRuntimeConfig.GetCurrentProvider();
		string dbName = (await _projectAccessor.GetProjectAsync()).Info.Id.ToLower() + "_data";
		Compiler compiler = dataRuntimeProvider.Get<Compiler, int>(0);
		return new QueryFactory(_dataRuntimeConfig.GetDbConnection(dbName), compiler);
	}

	private async Task<Query> BuildQuery(QueryFactory queryFactory, Guid tableId, List<(string FieldName, string Operator, object? Value)> conditions)
	{
		Query query = queryFactory.Query(tableId.ToString());
		foreach (var condition in conditions)
		{
			query = ((!condition.Operator.Equals("in", StringComparison.OrdinalIgnoreCase) || !(condition.Value is IEnumerable<object> values)) ? query.Where(condition.FieldName, condition.Operator, condition.Value) : query.WhereIn(condition.FieldName, values));
		}
		return query;
	}

	private void PushChanged(Guid tableId)
	{
		_pubSubClient.Publish(new DataPipelineEvent(_pubSubClient.GetTableChangedTopic(tableId.ToString()), null));
	}
}
