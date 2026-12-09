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
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class GlobalParameterService : SortableBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>, IGlobalParameterService, ISortableBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>, IBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>
{
	private readonly IGlobalParameterRepository _repository;

	private readonly IApiServiceConfigRepository _apiServiceConfigRepository;

	private readonly IGlobalParameterAdjustRepository _adjustRepository;

	public GlobalParameterService(IGlobalParameterRepository repository, IMapper mapper, ILanguageRoot languageRoot, IApiServiceConfigRepository apiServiceConfigRepository, IGlobalParameterAdjustRepository adjustRepository, ILogger<GlobalParameterService> logger)
		: base((IRepository<GlobalParameter>)repository, mapper, languageRoot, (ILogger<SortableBaseService<GlobalParameter, GlobalParameterDto, GlobalParameterCreateDto, GlobalParameterUpdateDto>>)logger)
	{
		_repository = repository;
		_apiServiceConfigRepository = apiServiceConfigRepository;
		_adjustRepository = adjustRepository;
	}

	public async Task<IEnumerable<GlobalParameterDto>> GetListAsync(GlobalParameterQueryDto queryDto)
	{
		List<GlobalParameter> source = await _repository.AsQueryable().WhereIf(queryDto.ApiServiceId.HasValue, (GlobalParameter e) => e.ApiServiceId == queryDto.ApiServiceId).WhereIf(queryDto.Position.HasValue, (GlobalParameter e) => (int?)e.Position == (int?)queryDto.Position)
			.OrderBy(OrderBySelector)
			.ToListAsync()
			.ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<GlobalParameterDto>>(source);
	}

	[Transactional]
	public async Task<IEnumerable<GlobalParameterDto>> SaveListAsync(GlobalParameterBatchSaveDto dto)
	{
		await ValidateApiService(dto.ApiServiceId).ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameter> entities = await (from e in _repository.AsQueryable()
			where e.ApiServiceId == dto.ApiServiceId
			select e).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameterFullSaveDto> list = dto.Parameters.ToList();
		if (list.Count == 0)
		{
			await _repository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			await DeleteAdjustsAsync(entities.Select((GlobalParameter e) => e.Id).ToList()).ConfigureAwait(continueOnCapturedContext: false);
			return Array.Empty<GlobalParameterDto>();
		}
		foreach (GlobalParameterFullSaveDto item in list)
		{
			ValidateDataType(item.DataType);
		}
		List<GlobalParameter> deletingEntities = new List<GlobalParameter>();
		List<GlobalParameter> updatingEntities = new List<GlobalParameter>();
		List<GlobalParameter> creatingEntities = new List<GlobalParameter>();
		Dictionary<ParameterPosition, List<GlobalParameter>> dictionary = new Dictionary<ParameterPosition, List<GlobalParameter>>();
		List<Guid> deletingAdjustIds = new List<Guid>();
		foreach (GlobalParameterFullSaveDto saveDto in list)
		{
			GlobalParameter globalParameter = entities.Find((GlobalParameter e) =>
			{
				Guid id = e.Id;
				Guid? id2 = saveDto.Id;
				return id == id2;
			});
			if (globalParameter == null)
			{
				globalParameter = Mapper.Map<GlobalParameter>(saveDto);
				globalParameter.ApiServiceId = dto.ApiServiceId;
				creatingEntities.Add(globalParameter);
			}
			else
			{
				if (saveDto.Enabled != globalParameter.Enabled)
				{
					deletingAdjustIds.Add(globalParameter.Id);
				}
				Mapper.Map(saveDto, globalParameter);
				updatingEntities.Add(globalParameter);
				entities.Remove(globalParameter);
			}
			if (!dictionary.TryGetValue(globalParameter.Position, out var value))
			{
				value = new List<GlobalParameter>();
				dictionary[globalParameter.Position] = value;
			}
			value.Add(globalParameter);
			globalParameter.Sort = value.Count;
		}
		deletingEntities.AddRange(entities);
		if (deletingEntities.Count > 0)
		{
			await _repository.DeleteRangeAsync(deletingEntities).ConfigureAwait(continueOnCapturedContext: false);
			deletingAdjustIds.AddRange(deletingEntities.Select((GlobalParameter e) => e.Id));
		}
		if (creatingEntities.Count > 0)
		{
			await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (updatingEntities.Count > 0)
		{
			await _repository.UpdateRangeAsync(updatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		await DeleteAdjustsAsync(deletingAdjustIds).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<GlobalParameter> source = creatingEntities.Concat(updatingEntities);
		source = source.OrderBy((GlobalParameter t) => t.Sort).ToList();
		return Mapper.Map<IEnumerable<GlobalParameterDto>>(source);
	}

	public async Task<GlobalParameterDto> SaveEnabledAsync(Guid id, bool enabled)
	{
		GlobalParameter entity = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		if (enabled != entity.Enabled)
		{
			entity.Enabled = enabled;
			await _repository.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
			await DeleteAdjustsAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		}
		return Mapper.Map<GlobalParameterDto>(entity);
	}

	[Transactional]
	public async Task DeleteByApiServiceAsync(Guid apiServiceId)
	{
		await DeleteManyAsync(await (from e in _repository.AsQueryable()
			where e.ApiServiceId == apiServiceId
			select e).ToListAsync().ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override Expression<Func<GlobalParameter, bool>> GetSortableFilter(GlobalParameter entity)
	{
		return (GlobalParameter e) => e.ApiServiceId == entity.ApiServiceId && (int)e.Position == (int)entity.Position;
	}

	protected override async Task ValidateCreatingAsync(GlobalParameterCreateDto dto)
	{
		ValidateDataType(dto.DataType);
		if (dto.Position == ParameterPosition.Path)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:GlobalParameter:PositionNotSupport", Array.Empty<object>()]);
		}
		await ValidateApiService(dto.ApiServiceId).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override Task ValidateUpdatingAsync(GlobalParameterUpdateDto dto, GlobalParameter entity)
	{
		ValidateDataType(dto.DataType);
		return Task.CompletedTask;
	}

	protected override async Task<GlobalParameterDto> UpdateAsync(GlobalParameter entity, GlobalParameterUpdateDto dto)
	{
		await ValidateUpdatingAsync(dto, entity).ConfigureAwait(continueOnCapturedContext: false);
		bool enabledChanged = entity.Enabled != dto.Enabled;
		Mapper.Map(dto, entity);
		await BeforeUpdateAsync(entity, dto).ConfigureAwait(continueOnCapturedContext: false);
		entity = await _repository.UpdateAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		if (enabledChanged)
		{
			await DeleteAdjustsAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		}
		return Mapper.Map<GlobalParameterDto>(entity);
	}

	protected override async Task OnDeleteAsync(GlobalParameter entity)
	{
		await DeleteAdjustsAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task OnDeleteManyAsync(ICollection<GlobalParameter> entities)
	{
		List<Guid> globalParameterIds = entities.Select((GlobalParameter e) => e.Id).ToList();
		await DeleteAdjustsAsync(globalParameterIds).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task DeleteAdjustsAsync(Guid globalParameterId)
	{
		List<GlobalParameterAdjust> entities = await (from e in _adjustRepository.AsQueryable()
			where e.GlobalParameterId == globalParameterId
			select e).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		await _adjustRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task DeleteAdjustsAsync(List<Guid> globalParameterIds)
	{
		if (globalParameterIds.Count != 0)
		{
			List<GlobalParameterAdjust> entities = await (from e in _adjustRepository.AsQueryable()
				where globalParameterIds.Contains(e.GlobalParameterId)
				select e).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
			await _adjustRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private void ValidateDataType(string dataType)
	{
		if (!DataTypeHelper.IsSupportGlobalParameter(dataType))
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:GlobalParameter:DataTypeNotSupport", Array.Empty<object>()]);
		}
	}

	private async Task ValidateApiService(Guid apiServiceId)
	{
		if (await _apiServiceConfigRepository.FindAsync(apiServiceId).ConfigureAwait(continueOnCapturedContext: false) == null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { apiServiceId }]);
		}
	}
}
