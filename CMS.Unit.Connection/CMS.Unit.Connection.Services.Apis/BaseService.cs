using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Entities.Apis;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class BaseService<TEntity, TDto, TCreateDto, TUpdateDto> : IBaseService<TEntity, TDto, TCreateDto, TUpdateDto> where TEntity : class, IEntity where TDto : IDto where TUpdateDto : IDto
{
	private readonly IRepository<TEntity> _repository;

	protected virtual Expression<Func<TEntity, object>> OrderBySelector => (TEntity e) => e.Id;

	protected IMapper Mapper { get; }

	protected ILanguageRoot Language { get; }

	protected ILogger<BaseService<TEntity, TDto, TCreateDto, TUpdateDto>> Logger { get; }

	protected BaseService(IRepository<TEntity> repository, IMapper mapper, ILanguageRoot languageRoot, ILogger<BaseService<TEntity, TDto, TCreateDto, TUpdateDto>> logger)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		Mapper = mapper ?? throw new ArgumentNullException("mapper");
		Language = languageRoot;
		Logger = logger;
	}

	public virtual async Task<TDto?> GetOneAsync(Guid id)
	{
		TEntity source = await _repository.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<TDto>(source);
	}

	public virtual async Task<IEnumerable<TDto>> GetListAsync()
	{
		List<TEntity> source = await _repository.AsQueryable().OrderBy(OrderBySelector).ToListAsync()
			.ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<TDto>>(source);
	}

	public virtual async Task<IEnumerable<TDto>> GetListAsync(IEnumerable<Guid> ids)
	{
		List<TEntity> source = await (from e in _repository.AsQueryable()
			where ids.Contains(e.Id)
			select e).OrderBy(OrderBySelector).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<TDto>>(source);
	}

	[Transactional]
	public virtual async Task<TDto> CreateAsync(TCreateDto dto)
	{
		await ValidateCreatingAsync(dto).ConfigureAwait(continueOnCapturedContext: false);
		TEntity entity = Mapper.Map<TEntity>(dto);
		await BeforeCreateAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		entity = await _repository.AddAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		await AfterCreatedAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<TDto>(entity);
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> CreateManyAsync(IEnumerable<TCreateDto> dtos)
	{
		List<TCreateDto> dtoList = dtos.ToList();
		await ValidateCreatingManyAsync(dtoList).ConfigureAwait(continueOnCapturedContext: false);
		List<TEntity> entities = Mapper.Map<List<TEntity>>(dtoList);
		await BeforeCreateManyAsync(entities, dtoList).ConfigureAwait(continueOnCapturedContext: false);
		await _repository.AddRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		await AfterCreatedManyAsync(entities, dtoList).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<TDto>>(entities);
	}

	[Transactional]
	public virtual async Task<TDto> UpdateAsync(TUpdateDto dto)
	{
		TEntity entity = await GetAndCheckExistsAsync(dto.Id).ConfigureAwait(continueOnCapturedContext: false);
		TDto result = await UpdateAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		await AfterUpdatedAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		return result;
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> UpdateManyAsync(IEnumerable<TUpdateDto> dtos)
	{
		if (dtos == null)
		{
			throw new ArgumentNullException("dtos");
		}
		List<TDto> list = new List<TDto>();
		foreach (TUpdateDto dto in dtos)
		{
			List<TDto> list2 = list;
			list2.Add(await UpdateAsync(dto).ConfigureAwait(continueOnCapturedContext: false));
		}
		return list;
	}

	[Transactional]
	public virtual async Task DeleteAsync(Guid id)
	{
		await DeleteAsync(await _repository.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public virtual async Task DeleteManyAsync(IEnumerable<Guid> ids)
	{
		await DeleteManyAsync(await (from e in _repository.AsQueryable()
			where ids.Contains(e.Id)
			select e).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual Task ValidateCreatingAsync(TCreateDto dto)
	{
		return Task.CompletedTask;
	}

	protected virtual async Task ValidateCreatingManyAsync(ICollection<TCreateDto> dtos)
	{
		if (dtos == null)
		{
			throw new ArgumentNullException("dtos");
		}
		List<TCreateDto> list = dtos.ToList();
		foreach (TCreateDto item in list)
		{
			await ValidateCreatingAsync(item).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Task BeforeCreateAsync(TEntity entity, TCreateDto dto)
	{
		return Task.CompletedTask;
	}

	protected virtual async Task BeforeCreateManyAsync(ICollection<TEntity> entities, ICollection<TCreateDto> dtos)
	{
		for (int i = 0; i < Enumerable.Count(entities); i++)
		{
			await BeforeCreateAsync(entities.ElementAt(i), dtos.ElementAt(i)).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Task AfterCreatedAsync(TEntity entity, TCreateDto dto)
	{
		return Task.CompletedTask;
	}

	protected virtual async Task AfterCreatedManyAsync(ICollection<TEntity> entities, ICollection<TCreateDto> dtos)
	{
		for (int i = 0; i < Enumerable.Count(entities); i++)
		{
			await AfterCreatedAsync(entities.ElementAt(i), dtos.ElementAt(i)).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Task ValidateUpdatingAsync(TUpdateDto dto, TEntity entity)
	{
		return Task.CompletedTask;
	}

	protected virtual async Task BeforeUpdateAsync(TEntity entity, TUpdateDto dto)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task<TDto> UpdateAsync(TEntity entity, TUpdateDto dto)
	{
		await ValidateUpdatingAsync(dto, entity).ConfigureAwait(continueOnCapturedContext: false);
		Mapper.Map(dto, entity);
		await BeforeUpdateAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		entity = await _repository.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<TDto>(entity);
	}

	protected virtual async Task AfterUpdatedAsync(TEntity entity, TUpdateDto dto)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task ValidateDeletingAsync(TEntity entity)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task ValidateDeletingManyAsync(ICollection<TEntity> entities)
	{
		foreach (TEntity entity in entities)
		{
			await ValidateDeletingAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual async Task OnDeleteAsync(TEntity entity)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual async Task OnDeleteManyAsync(ICollection<TEntity> entities)
	{
		foreach (TEntity entity in entities)
		{
			await OnDeleteAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual async Task DeleteAsync(TEntity? entity)
	{
		if (entity != null)
		{
			await ValidateDeletingAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.DeleteAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
			await OnDeleteAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual async Task DeleteManyAsync(ICollection<TEntity> entities)
	{
		if (entities.Any())
		{
			await ValidateDeletingManyAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			await OnDeleteManyAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual async Task<TEntity> GetAndCheckExistsAsync(Guid id)
	{
		TEntity val = await _repository.FindAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (val == null)
		{
			throw new ArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { id }]);
		}
		return val;
	}
}
