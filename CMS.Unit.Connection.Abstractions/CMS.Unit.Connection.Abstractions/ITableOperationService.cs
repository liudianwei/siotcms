using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Commons;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Dtos.DiagramQueries;

namespace CMS.Unit.Connection.Abstractions;

public interface ITableOperationService
{
	const string TableReplacement = "_$TABLE$_";

	Task<int> InsertAsync(long tableId, IEnumerable<IDictionary<string, object?>> values);

	Task<int> UpdateAsync(long tableId, IDictionary<string, object?> values, IEnumerable<Condition> conditions);

	Task<int> DeleteAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0);

	Task<IEnumerable<IDictionary<string, object?>>> QueryToWriteAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0);

	Task<IEnumerable<IDictionary<string, object?>>> QueryAsync(long tableId, IEnumerable<Condition> conditions, IEnumerable<Sorting> sorting, int limit = 0);

	Task<IEnumerable<DBConnectionItemSimpleDto>> GetItemsAsync(DBConnectionItemType itemType = DBConnectionItemType.None);

	Task<DBConnectionItemSimpleDto> GetItemAsync(long tableId);

	Task<IEnumerable<DataTableFieldDto>> GetFieldsAsync(long tableId);

	Task<IEnumerable<TreeNode>> GetTreeAsync(DBConnectionItemType type = DBConnectionItemType.None);

	Task<object> ExecuteReaderAsync(long tableId, string sql, IDictionary<string, object?> parameters, Func<IDataReader, object> func);

	Task<long> CountQueryAsync(long tableId, string sql, IDictionary<string, object?> parameters);

	Task<object?> QuerySingleAsync(long tableId, string sql, IDictionary<string, object?> parameters);

	Task<(object DataReader, long? Total)> ExecuteReaderAsync(DiagramQueryDto queryDto, Func<IDataReader, object> func);

	Task<Dictionary<string, Dictionary<string, object>>> QueryMergeAsync(DiagramQueryDto queryDto);

	Task<object> QueryColumnAsync(long tableId, string fieldName, int? limit, bool distinct, Func<IDataReader, object> func);

	Task<long> QueryCountAsync(DiagramQueryDto queryDto);

	Task<object?> QueryReportSubAsync(ReportQueryDto queryDto, Func<IDataReader, object> func);

	Task<object?> QueryReportMainAsync(ReportQueryDto queryDto, Func<IDataReader, object> func);
}
