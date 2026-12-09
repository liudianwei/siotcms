using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiParameterService : ISortableTreeService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>, IBaseService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>
{
	Task<ApiParametersAllDto> GetAllByApiAsync(Guid apiId);

	Task SaveFromExcelAsync(Guid apiId, ApiConfigImportDto apiDto, bool isNewApi = true);

	Task CopyFromApiAsync(Guid sourceApiId, Guid targetApiId);

	Task<IEnumerable<ApiParameterTreeNodeDto>> ImportFromJsonAsync(ApiParameterQuickImportDto dto);

	Task<IEnumerable<ApiParameterTreeNodeDto>> ImportFromXmlAsync(ApiParameterQuickImportDto dto);

	IEnumerable<ApiParameterTreeNodeDto> DeserializeFromJson(ApiParameterQuickDeserializeDto dto);

	IEnumerable<ApiParameterTreeNodeDto> DeserializeFromXml(ApiParameterQuickDeserializeDto dto);

	Task SaveRequestParameters(Guid apiId, IEnumerable<ApiParameterImportDto> headers, IEnumerable<ApiParameterImportDto> queryParameters, IEnumerable<ApiParameterImportDto> pathVariables, IEnumerable<ApiParameterImportDto> bodyParameters);

	Task DeleteByApiAsync(Guid apiId);

	Task DeleteByApisAsync(IEnumerable<Guid> apiIds);
}
