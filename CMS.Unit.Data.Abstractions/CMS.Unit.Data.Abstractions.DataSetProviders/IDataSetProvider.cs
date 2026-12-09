using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Abstractions.DataSetProviders;

public interface IDataSetProvider
{
	const string DefaultProviderKey = "data";

	const string ConnectionProviderKey = "connection";

	string Key { get; }

	string Name { get; }

	int Order { get; set; }

	IEnumerable<ProviderOperationType> Operations { get; }

	Task<IEnumerable<DataSetNode>> GetDataTableTreeAsync();

	Task<IEnumerable<DataFieldDto>> GetDataFieldsAsync(string dataSetId);

	Task<MigratorTypeInfo> GetMigratorTypeInfoAsync(GetDataRequest request);

	Task<IEnumerable<IDictionary<string, object?>>?> QueryOriginalAsync(string dataSetId, int limit, int skip = 0);

	Task<GetDataResultBack?> QueryDataAsync(GetDataRequest request, Action<MigratorTypeInfo, QueryExecuteContext>? action = null, ReplyNameModes replyNameMode = ReplyNameModes.ReplaceId);

	Task<WebQueryMulityResult> QueryMulityAsync(MultipleQueryRequest multipleQuery);

	Task<QueryColumnResult?> QueryColumnAsync(string dataSetId, string fieldName, int? limit, bool distinct);

	Task<IEnumerable<IDictionary<string, string?>>> SelectAsync(GetDataRequest request);

	Task<int> InsertAsync(string dataSetId, IDictionary<string, string?> data);

	Task<int> UpdateAsync(UpdateRequest request);

	Task<int> DeleteAsync(GetDataRequest request);
}
