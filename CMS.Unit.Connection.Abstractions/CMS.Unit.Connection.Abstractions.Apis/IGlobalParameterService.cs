using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IGlobalParameterService : ISortableBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>, IBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>
{
	Task<IEnumerable<GlobalParameterDto>> GetListAsync(GlobalParameterQueryDto queryDto);

	Task<IEnumerable<GlobalParameterDto>> SaveListAsync(GlobalParameterBatchSaveDto dto);

	Task<GlobalParameterDto> SaveEnabledAsync(Guid id, bool enabled);

	Task DeleteByApiServiceAsync(Guid apiServiceId);
}
