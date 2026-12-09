using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Entities.Apis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class SortableBaseService<TEntity, TDto, TCreateDto, TUpdateDto> : BaseService<TEntity, TDto, TCreateDto, TUpdateDto>, ISortableBaseService<TEntity, TDto, TCreateDto, TUpdateDto>, IBaseService<TEntity, TDto, TCreateDto, TUpdateDto> where TEntity : class, ISortableEntity where TDto : IDto where TUpdateDto : IDto
{
	private readonly IRepository<TEntity> _repository;

	protected override Expression<Func<TEntity, object>> OrderBySelector => (TEntity e) => e.Sort;

	protected SortableBaseService(IRepository<TEntity> repository, IMapper mapper, ILanguageRoot languageRoot, ILogger<SortableBaseService<TEntity, TDto, TCreateDto, TUpdateDto>> logger)
		: base(repository, mapper, languageRoot, (ILogger<BaseService<TEntity, TDto, TCreateDto, TUpdateDto>>)logger)
	{
		_repository = repository;
	}

	[Transactional]
	public async Task MoveToUpper(Guid id, Guid referenceId)
	{
		(TEntity, TEntity) tuple = await ValidateMoveAsync(id, referenceId).ConfigureAwait(continueOnCapturedContext: false);
		TEntity entity = tuple.Item1;
		TEntity item = tuple.Item2;
		int targetSort = item.Sort;
		List<TEntity> list = await QueryableExtensions.ToListAsync((from e in _repository.AsQueryable()
			where e.Sort >= targetSort && e.Id != id
			select e).Where(GetSortableFilter(entity))).ConfigureAwait(continueOnCapturedContext: false);
		foreach (TEntity item2 in list)
		{
			TEntity current = item2;
			int sort = current.Sort;
			current.Sort = sort + 1;
		}
		entity.Sort = targetSort;
		await _repository.UpdateRangeAsync(list.Append(entity)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task MoveToLower(Guid id, Guid referenceId)
	{
		(TEntity, TEntity) tuple = await ValidateMoveAsync(id, referenceId).ConfigureAwait(continueOnCapturedContext: false);
		TEntity item = tuple.Item1;
		TEntity reference = tuple.Item2;
		List<TEntity> list = (from e in _repository.AsQueryable()
			where e.Sort > reference.Sort && e.Id != id
			select e).Where(GetSortableFilter(item)).AsEnumerable().ToList();
		foreach (TEntity item2 in list)
		{
			TEntity current = item2;
			int sort = current.Sort;
			current.Sort = sort + 1;
		}
		item.Sort = reference.Sort + 1;
		await _repository.UpdateRangeAsync(list.Append(item)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task MoveUpAsync(Guid id)
	{
		TEntity entity = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		TEntity val = await (from e in (from e in _repository.AsQueryable()
				where e.Sort < entity.Sort
				select e).Where(GetSortableFilter(entity))
			orderby e.Sort
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (val != null)
		{
			TEntity val2 = entity;
			TEntity val3 = val;
			int sort = val.Sort;
			int sort2 = entity.Sort;
			val2.Sort = sort;
			val3.Sort = sort2;
			List<TEntity> entities = new List<TEntity> { entity, val };
			await _repository.UpdateRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task MoveDownAsync(Guid id)
	{
		TEntity entity = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		TEntity val = await (from e in (from e in _repository.AsQueryable()
				where e.Sort > entity.Sort
				select e).Where(GetSortableFilter(entity))
			orderby e.Sort
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (val != null)
		{
			TEntity val2 = entity;
			TEntity val3 = val;
			int sort = val.Sort;
			int sort2 = entity.Sort;
			val2.Sort = sort;
			val3.Sort = sort2;
			List<TEntity> entities = new List<TEntity> { entity, val };
			await _repository.UpdateRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task MoveToTopAsync(Guid id)
	{
		TEntity entity = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		TEntity val = await (from e in (from e in _repository.AsQueryable()
				where e.Id != id
				select e).Where(GetSortableFilter(entity))
			orderby e.Sort
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (val != null)
		{
			entity.Sort = val.Sort - 1;
			await _repository.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task MoveToBottomAsync(Guid id)
	{
		TEntity entity = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		TEntity val = await (from e in (from e in _repository.AsQueryable()
				where e.Id != id
				select e).Where(GetSortableFilter(entity))
			orderby e.Sort descending
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (val != null)
		{
			entity.Sort = val.Sort + 1;
			await _repository.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Expression<Func<TEntity, bool>> GetSortableFilter(TEntity entity)
	{
		return (TEntity e) => true;
	}

	protected override async Task BeforeCreateAsync(TEntity entity, TCreateDto dto)
	{
		entity.Sort = await GetNextSort(entity).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task BeforeCreateManyAsync(ICollection<TEntity> entities, ICollection<TCreateDto> dtos)
	{
		int num = await GetNextSort(entities.First()).ConfigureAwait(continueOnCapturedContext: false);
		foreach (TEntity entity in entities)
		{
			entity.Sort = num++;
		}
	}

	protected async Task<int> GetNextSort(TEntity entity)
	{
		TEntity val = await (from e in _repository.AsQueryable().Where(GetSortableFilter(entity))
			orderby e.Sort descending
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		return (val == null) ? 1 : (val.Sort + 1);
	}

	private async Task<(TEntity Entity, TEntity Reference)> ValidateMoveAsync(Guid id, Guid referenceId)
	{
		if (id == referenceId)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:MoveSameSourceReference", Array.Empty<object>()]);
		}
		return (Entity: await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false), Reference: await GetAndCheckExistsAsync(referenceId).ConfigureAwait(continueOnCapturedContext: false));
	}
}
