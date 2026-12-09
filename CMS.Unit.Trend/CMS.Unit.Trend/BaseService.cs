using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend;

public class BaseService<TEntity, TDto, TCreateDTO, TUpdateDTO> : IBaseService<TEntity, TDto, TCreateDTO, TUpdateDTO> where TEntity : EntityBase
{
	protected readonly IRepository<TEntity> _repository;

	protected readonly IMapper _mapper;

	protected readonly ILanguageRoot _root;

	protected virtual Expression<Func<TEntity, object>> OrderBySelector => (TEntity e) => e.Id;

	public IRepository<TEntity> Repository => _repository;

	public BaseService(IRepository<TEntity> repository, IMapper mapper, ILanguageRoot root)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		_mapper = mapper ?? throw new ArgumentNullException("mapper");
		_root = root ?? throw new ArgumentNullException("root");
	}

	[Transactional]
	public virtual async Task<TDto?> GetByIdAsync(int id)
	{
		return (await GetListAsync(new int[1] { id })).FirstOrDefault();
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> GetListAsync(IEnumerable<int> ids)
	{
		IMapper mapper = _mapper;
		return mapper.Map<IEnumerable<TDto>>(await (from e in _repository.AsQueryable()
			where ids.Contains(e.Id)
			select e).OrderBy(OrderBySelector).ToListAsync());
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> GetListAsync()
	{
		IMapper mapper = _mapper;
		return mapper.Map<IEnumerable<TDto>>(await _repository.AsQueryable().OrderBy(OrderBySelector).ToListAsync());
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> AddAsync(IEnumerable<TCreateDTO> dtos)
	{
		ValidateAdding(dtos);
		int[] ids = (await _repository.AddRangeAsync(_mapper.Map<IEnumerable<TEntity>>(dtos))).Select((TEntity e) => e.Id).ToArray();
		return await GetListAsync(ids);
	}

	[Transactional]
	public virtual async Task<TDto> AddAsync(TCreateDTO dto)
	{
		return (await AddAsync(new TCreateDTO[1] { dto })).First();
	}

	[Transactional]
	public virtual async Task<IEnumerable<TDto>> UpdateAsync(IEnumerable<TUpdateDTO> dtos)
	{
		ValidateUpdating(dtos);
		return await GetListAsync((await _repository.UpdateRangeAsync(_mapper.Map<IEnumerable<TEntity>>(dtos))).Select((TEntity e) => e.Id).ToArray());
	}

	[Transactional]
	public virtual async Task<TDto> UpdateAsync(TUpdateDTO dto)
	{
		return (await UpdateAsync(new TUpdateDTO[1] { dto })).First();
	}

	[Transactional]
	public virtual async Task DeleteAsync(IEnumerable<int> ids)
	{
		TEntity[] entities = (from e in _repository.AsQueryable()
			where ids.Contains(e.Id)
			select e).ToArray();
		await DeleteAsync(entities);
	}

	[Transactional]
	public virtual async Task DeleteAsync(IEnumerable<TEntity> entities)
	{
		ValidateDeleting(entities);
		await _repository.DeleteRangeAsync(entities);
	}

	protected string Root(string key, params object[] args)
	{
		return _root[Constants.ModuleName + ":" + key, args];
	}

	public virtual void ValidateDeleting(IEnumerable<TEntity> dtos)
	{
	}

	public virtual void ValidateAdding(IEnumerable<TCreateDTO> dtos)
	{
		if (dtos == null)
		{
			throw new ArgumentNullException("dtos");
		}
		dtos.Trim();
	}

	public virtual void ValidateUpdating(IEnumerable<TUpdateDTO> dtos)
	{
		if (dtos == null)
		{
			throw new ArgumentNullException("dtos");
		}
		dtos.Trim();
	}

	protected void CheckNull(string? value, string errorKey)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new MySmartException(EExceptionType.Required, errorKey);
		}
	}
}
