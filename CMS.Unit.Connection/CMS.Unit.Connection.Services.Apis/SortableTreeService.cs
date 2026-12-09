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

public class SortableTreeService<TEntity, TDto, TCreateDto, TUpdateDto> : BaseService<TEntity, TDto, TCreateDto, TUpdateDto>, ISortableTreeService<TEntity, TDto, TCreateDto, TUpdateDto>, IBaseService<TEntity, TDto, TCreateDto, TUpdateDto> where TEntity : class, ISortableTreeEntity where TDto : IDto where TUpdateDto : IDto
{
	private readonly IRepository<TEntity> _repository;

	protected override Expression<Func<TEntity, object>> OrderBySelector => (TEntity e) => e.Sort;

	protected SortableTreeService(IRepository<TEntity> repository, IMapper mapper, ILanguageRoot languageRoot, ILogger<SortableTreeService<TEntity, TDto, TCreateDto, TUpdateDto>> logger)
		: base(repository, mapper, languageRoot, (ILogger<BaseService<TEntity, TDto, TCreateDto, TUpdateDto>>)logger)
	{
		_repository = repository;
	}

	[Transactional]
	public override async Task DeleteAsync(Guid id)
	{
		Guid[] ids = new Guid[1] { id };
		await DeleteManyAsync(ids).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public override async Task DeleteManyAsync(IEnumerable<Guid> ids)
	{
		List<TEntity> list = (from e in _repository.AsQueryable()
			where ids.Contains(e.Id)
			select e).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<TEntity> allEntities = _repository.AsQueryable().Where(GetAllNodesFilter(list.First())).ToList();
		HashSet<TEntity> hashSet = new HashSet<TEntity>(new EntityComparer<TEntity>());
		foreach (TEntity item in list)
		{
			hashSet.Add(item);
			hashSet.UnionWith(GetAllChildren(allEntities, item.Id));
		}
		await DeleteManyAsync(hashSet).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task MoveToUpper(Guid id, Guid referenceId)
	{
		(TEntity, TEntity, List<TEntity>) tuple = await ValidateMoveAsync(id, referenceId).ConfigureAwait(continueOnCapturedContext: false);
		TEntity entity = tuple.Item1;
		TEntity reference = tuple.Item2;
		int targetSort = reference.Sort;
		List<TEntity> source = (from e in tuple.Item3.AsQueryable()
			where e.ParentId == reference.ParentId && e.Sort >= targetSort && e.Id != entity.Id
			select e).AsEnumerable().ToList();
		for (int num = 0; num < Enumerable.Count(source); num++)
		{
			TEntity val = source.ElementAt(num);
			int sort = val.Sort;
			val.Sort = sort + 1;
		}
		entity.Sort = targetSort;
		entity.ParentId = reference.ParentId;
		await _repository.UpdateRangeAsync(source.Append(entity)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task MoveToLower(Guid id, Guid referenceId)
	{
		(TEntity, TEntity, List<TEntity>) tuple = await ValidateMoveAsync(id, referenceId).ConfigureAwait(continueOnCapturedContext: false);
		TEntity entity = tuple.Item1;
		TEntity reference = tuple.Item2;
		List<TEntity> source = (from e in tuple.Item3.AsQueryable()
			where e.ParentId == reference.ParentId && e.Sort >= reference.Sort && e.Id != reference.Id && e.Id != entity.Id
			select e).AsEnumerable().ToList();
		for (int num = 0; num < Enumerable.Count(source); num++)
		{
			TEntity val = source.ElementAt(num);
			int sort = val.Sort;
			val.Sort = sort + 1;
		}
		entity.ParentId = reference.ParentId;
		entity.Sort = reference.Sort + 1;
		await _repository.UpdateRangeAsync(source.Append(entity)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task MoveAsChildAsync(Guid id, Guid referenceId)
	{
		(TEntity, TEntity, List<TEntity>) tuple = await ValidateMoveAsync(id, referenceId).ConfigureAwait(continueOnCapturedContext: false);
		TEntity item = tuple.Item1;
		item.ParentId = referenceId;
		int num = (from e in tuple.Item3.AsQueryable()
			where e.ParentId == referenceId
			select e).Max((TEntity e) => e.Sort);
		item.Sort = num + 1;
		await _repository.UpdateAsync(item).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual Expression<Func<TEntity, bool>> GetSortableFilter(TEntity entity)
	{
		return (TEntity e) => e.ParentId == entity.ParentId;
	}

	protected virtual Expression<Func<TEntity, bool>> GetAllNodesFilter(TEntity entity)
	{
		return (TEntity e) => true;
	}

	protected override async Task BeforeCreateAsync(TEntity entity, TCreateDto dto)
	{
		entity.Sort = await GetNextSort(entity).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task BeforeCreateManyAsync(ICollection<TEntity> entities, ICollection<TCreateDto> dtos)
	{
		if (entities.Count == 0)
		{
			return;
		}
		List<TEntity> list = entities.ToList();
		int num = await GetNextSort(list.First()).ConfigureAwait(continueOnCapturedContext: false);
		foreach (TEntity item in list)
		{
			item.Sort = num++;
		}
	}

	protected async Task<int> GetNextSort(TEntity entity)
	{
		TEntity val = await (from e in _repository.AsQueryable().Where(GetSortableFilter(entity))
			orderby e.Sort descending
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		return (val == null) ? 1 : (val.Sort + 1);
	}

	protected List<TEntity> GetAllChildren(List<TEntity> allEntities, Guid? parentId)
	{
		List<TEntity> list = allEntities.Where((TEntity e) =>
		{
			Guid? parentId2 = e.ParentId;
			Guid? guid = parentId;
			if (parentId2.HasValue != guid.HasValue)
			{
				return false;
			}
			return !parentId2.HasValue || parentId2.GetValueOrDefault() == guid.GetValueOrDefault();
		}).ToList();
		List<TEntity> list2 = new List<TEntity>();
		if (list.Count == 0)
		{
			return list2;
		}
		list2.AddRange(list);
		foreach (TEntity item in list)
		{
			List<TEntity> allChildren = GetAllChildren(allEntities, item.Id);
			list2.AddRange(allChildren);
		}
		return list2;
	}

	private async Task<(TEntity Entity, TEntity Reference, List<TEntity> TreeEntities)> ValidateMoveAsync(Guid id, Guid referenceId)
	{
		if (id == referenceId)
		{
			throw new ArgumentException(Language["InterconnectionConfig:MoveSameSourceReference", Array.Empty<object>()]);
		}
		TEntity val = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		List<TEntity> list = _repository.AsQueryable().Where(GetAllNodesFilter(val)).AsEnumerable()
			.ToList();
		TEntity val2 = list.FirstOrDefault((TEntity e) => e.Id == referenceId);
		if (val2 == null)
		{
			throw new ArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { id }]);
		}
		TEntity referenceParent = val2;
		do
		{
			if (id == referenceParent.Id)
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:MoveCircularReference", Array.Empty<object>()]);
			}
			referenceParent = list.FirstOrDefault((TEntity e) =>
			{
				Guid id2 = e.Id;
				Guid? parentId2 = referenceParent.ParentId;
				return id2 == parentId2;
			});
		}
		while (referenceParent != null && referenceParent.ParentId.HasValue);
		Guid? parentId = val2.ParentId;
		if (id == parentId)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:MoveCircularReference", Array.Empty<object>()]);
		}
		return (Entity: val, Reference: val2, TreeEntities: list);
	}
}
