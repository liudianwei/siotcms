namespace CMS.Unit.Trend.Abstractions.Abstractions;

public interface ITrendDataService
{
	QueryRealTimeResponse QueryRealTime(QueryRealTimeRequest request);

	QueryHistoryResponse QueryRealTime(QueryHistoryRequest request);
}
