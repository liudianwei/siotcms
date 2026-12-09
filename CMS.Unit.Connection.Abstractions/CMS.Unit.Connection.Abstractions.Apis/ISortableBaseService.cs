using System;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface ISortableBaseService<TEntity, TDto, TCreatDto, TUpdateDto> : IBaseService<TEntity, TDto, TCreatDto, TUpdateDto> where TEntity : ISortableEntity where TDto : IDto where TUpdateDto : IDto
{
	Task MoveToUpper(Guid id, Guid referenceId);

	Task MoveToLower(Guid id, Guid referenceId);

	Task MoveUpAsync(Guid id);

	Task MoveDownAsync(Guid id);

	Task MoveToTopAsync(Guid id);

	Task MoveToBottomAsync(Guid id);
}
