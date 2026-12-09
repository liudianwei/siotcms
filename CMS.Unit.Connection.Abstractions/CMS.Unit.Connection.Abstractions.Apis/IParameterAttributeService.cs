using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IParameterAttributeService
{
	Task SaveAllAsync(ParameterAttributeBatchSaveDto dto);

	Task CreateManyAsync(IEnumerable<ParameterAttribute> entities);

	Task DeleteByParameterIdsAsync(IEnumerable<Guid> parameterIds);

	Task<IDictionary<Guid, IEnumerable<ParameterAttributeDto>>> GetByParameterIdsAsync(IEnumerable<Guid> parameterIds);
}
