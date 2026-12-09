using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Abstractions.DataSetProviders.Models;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;

namespace CMS.Unit.Data.Abstractions;

public interface IDataService
{
	IEnumerable<DataSetProviderDto> GetProviderDtos();

	Task<IEnumerable<DataSetNode>> GetDataSetTreeAsync(string? key = null);

	Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string? key, string dataSetId);

	Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetProviderDataRequest request);

	Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(GetOriginalDataRequest request);

	Task<GetDataResultBack?> QueryDataAsync(GetProviderDataRequest request, Utf8JsonWriter writer, string lang);

	Task<WebQueryMulityResult> QueryMulityAsync(ProviderMultipleQueryRequest multipleQuery);

	Task<QueryColumnResult?> QueryColumnAsync(string? key, string tableId, string fieldName, int? limit, bool distinct);

	Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetProviderDataRequest request);

	Task<int> InsertAsync(string? key, string dataSetId, IDictionary<string, string?> data);

	Task<int> UpdateAsync(UpdateProviderRequest request);

	Task<int> DeleteAsync(GetProviderDataRequest request);

	Task ExportQueryAsync(GetProviderDataRequest request, TextWriter writer);

	Task<QueryExcelResultBase> QueryExcelAsync(object input, GetProviderDataRequest[] requests, ToExcelMode mode, string lang);
}
