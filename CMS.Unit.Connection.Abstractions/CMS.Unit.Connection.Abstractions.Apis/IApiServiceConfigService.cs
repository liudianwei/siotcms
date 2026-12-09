using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IApiServiceConfigService : IBaseService<ApiServiceConfig, ApiServiceConfigDto, ApiServiceConfigCreateDto, ApiServiceConfigUpdateDto>
{
	Task<IEnumerable<ApiServiceConfigDto>> GetEnabledListAsync();

	Task<bool> TestConnectionAsync(ApiServiceConfigCreateDto dto);
}
