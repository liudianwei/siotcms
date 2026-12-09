using System;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection.Abstractions.Apis;

public interface ISortableTreeService<TEntity, TDto, TCreatDto, TUpdateDto> : IBaseService<TEntity, TDto, TCreatDto, TUpdateDto> where TEntity : ISortableTreeEntity where TDto : IDto where TUpdateDto : IDto
{
	Task MoveToUpper(Guid id, Guid referenceId);

	Task MoveToLower(Guid id, Guid referenceId);

	Task MoveAsChildAsync(Guid id, Guid referenceId);
}
