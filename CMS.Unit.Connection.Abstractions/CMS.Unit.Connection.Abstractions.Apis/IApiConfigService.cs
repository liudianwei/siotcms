using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiConfigService : ISortableBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>, IBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>
{
	Task<ApiConfigDto> CreateEmptyAsync(Guid apiServiceId);

	Task<ApiConfigDto> CopyAsync(Guid id);

	Task<IEnumerable<ApiConfigDto>> UpdateFromExcelAsync(Guid apiServiceId, IEnumerable<ApiConfigImportDto> dtos);

	Task<ApiConfigDto> SaveRequestAsync(ApiConfigRequestSaveDto dto);

	Task<IEnumerable<ApiConfigDto>> GetListAsync(ApiConfigQueryDto queryDto);

	Task<IEnumerable<ApiConfigImportDto>> GetExcelListAsync(IEnumerable<Guid> ids);

	Task<IEnumerable<ApiConfigImportDto>> GetExcelListByApiServiceAsync(Guid apiServiceId);

	Task DeleteByApiServiceAsync(Guid apiServiceId);

	Task AdjustGlobalParameterEnabledAsync(Guid id, Guid globalParameterId, bool enabled);
}
