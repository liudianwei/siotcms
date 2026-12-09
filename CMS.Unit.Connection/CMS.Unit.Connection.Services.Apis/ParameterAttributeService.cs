using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Exceptions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Connection.Services.Apis;

public class ParameterAttributeService : IParameterAttributeService
{
	private readonly IParameterAttributeRepository _attributeRepository;

	private readonly IApiParameterRepository _apiParameterRepository;

	private readonly ILanguageRoot _language;

	private readonly IMapper _mapper;

	public ParameterAttributeService(IParameterAttributeRepository attributeRepository, IApiParameterRepository apiParameterRepository, ILanguageRoot language, IMapper mapper)
	{
		_attributeRepository = attributeRepository;
		_apiParameterRepository = apiParameterRepository;
		_language = language;
		_mapper = mapper;
	}

	[Transactional]
	public async Task SaveAllAsync(ParameterAttributeBatchSaveDto dto)
	{
		await ValidateParameter(dto.ParameterId).ConfigureAwait(continueOnCapturedContext: false);
		List<ParameterAttribute> list = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _attributeRepository.AsQueryable()
			where e.ParameterId == dto.ParameterId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		List<ParameterAttributeSaveDto> list2 = dto.Attributes.ToList();
		if (list2.Count == 0)
		{
			await _attributeRepository.DeleteRangeAsync(list).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		List<ParameterAttribute> list3 = new List<ParameterAttribute>();
		List<ParameterAttribute> updatingEntities = new List<ParameterAttribute>();
		List<ParameterAttribute> creatingEntities = new List<ParameterAttribute>();
		int num = 0;
		foreach (ParameterAttributeSaveDto saveDto in list2)
		{
			ParameterAttribute parameterAttribute = null;
			if (saveDto.Id.HasValue)
			{
				parameterAttribute = list.Find((ParameterAttribute e) =>
				{
					Guid id = e.Id;
					Guid? id2 = saveDto.Id;
					return id == id2;
				});
			}
			if (parameterAttribute == null)
			{
				parameterAttribute = _mapper.Map<ParameterAttribute>(saveDto);
				parameterAttribute.ParameterId = dto.ParameterId;
				creatingEntities.Add(parameterAttribute);
			}
			else
			{
				_mapper.Map(saveDto, parameterAttribute);
				updatingEntities.Add(parameterAttribute);
				list.Remove(parameterAttribute);
			}
			num = (parameterAttribute.Sort = num + 1);
		}
		list3.AddRange(list);
		await _attributeRepository.DeleteRangeAsync(list3).ConfigureAwait(continueOnCapturedContext: false);
		await _attributeRepository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		await _attributeRepository.UpdateRangeAsync(updatingEntities).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task CreateManyAsync(IEnumerable<ParameterAttribute> entities)
	{
		await _attributeRepository.AddRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task DeleteByParameterIdsAsync(IEnumerable<Guid> parameterIds)
	{
		List<ParameterAttribute> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _attributeRepository.AsQueryable()
			where parameterIds.Contains(e.ParameterId)
			select e).ConfigureAwait(continueOnCapturedContext: false);
		await _attributeRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IDictionary<Guid, IEnumerable<ParameterAttributeDto>>> GetByParameterIdsAsync(IEnumerable<Guid> parameterIds)
	{
		return (from e in await EntityFrameworkQueryableExtensions.ToListAsync(from e in _attributeRepository.AsQueryable()
				where parameterIds.Contains(e.ParameterId)
				select e).ConfigureAwait(continueOnCapturedContext: false)
			group e by e.ParameterId).ToDictionary((IGrouping<Guid, ParameterAttribute> g) => g.Key, (IGrouping<Guid, ParameterAttribute> g) => from e in g
			orderby e.Sort
			select _mapper.Map<ParameterAttributeDto>(e));
	}

	private async Task ValidateParameter(Guid parameterId)
	{
		if (await _apiParameterRepository.AsQueryable().FirstOrDefaultAsync((ApiParameter e) => e.Id == parameterId).ConfigureAwait(continueOnCapturedContext: false) == null)
		{
			throw new CMSArgumentException(_language["InterconnectionConfig:EntityNotFound", new object[1] { parameterId }]);
		}
	}
}
