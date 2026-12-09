using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.TimeSeries;

public interface ITimeSeriesOperator : IDisposable
{
	DateTime LastWriteTime { get; }

	ulong WriteCount { get; }

	int ItemsCount { get; }

	DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensate, string? every, string? mod, out string ql);

	DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensate);

	DbDataReader QueryVariables(IEnumerable<string> variables, string field, DateTime? beginTime, DateTime? endTime, int? skip, int? take, bool compensat, out string ql);

	VariableInsertItem? GetLastInsertItem(string variable);

	Task InitAsync(ITimeSeriesIdentity identity);

	int Insert(List<VariableInsertItem> insertDatas);

	Task<int> InsertAsync(List<VariableInsertItem> insertDatas, CancellationToken token = default(CancellationToken));

	int EnsureTableCreated(IEnumerable<string> variables);

	int InitLastItems(Dictionary<string, string> varColumnName);
}
