using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface IBaseService<TEntity, TDto, TCreatDto, TUpdateDto> where TEntity : IEntity where TDto : IDto where TUpdateDto : IDto
{
	Task<TDto?> GetOneAsync(Guid id);

	Task<IEnumerable<TDto>> GetListAsync();

	Task<IEnumerable<TDto>> GetListAsync(IEnumerable<Guid> ids);

	Task<TDto> CreateAsync(TCreatDto dto);

	Task<IEnumerable<TDto>> CreateManyAsync(IEnumerable<TCreatDto> dtos);

	Task<TDto> UpdateAsync(TUpdateDto dto);

	Task<IEnumerable<TDto>> UpdateManyAsync(IEnumerable<TUpdateDto> dtos);

	Task DeleteAsync(Guid id);

	Task DeleteManyAsync(IEnumerable<Guid> ids);
}
