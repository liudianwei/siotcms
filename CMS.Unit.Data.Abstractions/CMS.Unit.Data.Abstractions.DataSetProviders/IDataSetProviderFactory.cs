using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public interface IDataSetProviderFactory
{
	IDataSetProvider GetProvider(string? key, string dataSetId);

	IEnumerable<DataSetProviderDto> GetProviderDtos();

	Task<IEnumerable<DataSetNode>> GetDataSetTreeAsync(string? key = null);

	Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string? key, string dataSetId);

	Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetProviderDataRequest request);

	Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string? key, string dataSetId, int limit, int skip = 0);

	Task<GetDataResultBack?> QueryDataAsync(GetProviderDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId);

	Task<WebQueryMulityResult> QueryMulityAsync(ProviderMultipleQueryRequest multipleQuery);

	Task<QueryColumnResult?> QueryColumnAsync(string? key, string tableId, string fieldName, int? limit, bool distinct);

	Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetProviderDataRequest request);

	Task<int> InsertAsync(string? key, string dataSetId, IDictionary<string, string?> data);

	Task<int> UpdateAsync(UpdateProviderRequest request);

	Task<int> DeleteAsync(GetProviderDataRequest request);
}
