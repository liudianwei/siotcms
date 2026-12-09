using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Trend.Abstractions;

public interface ICurveBusinessLabelDataService
{
	Task<QueryHistoryResponse> QueryHistoryAsync(QueryHistoryRequest request);

	Task<QueryRealTimeResponse> QueryRealTimeAsync(QueryRealTimeRequest request);

	Task<QueryColumnResult> QueryColumnAsync(int curveGroupId, string fieldName, int limit);
}
