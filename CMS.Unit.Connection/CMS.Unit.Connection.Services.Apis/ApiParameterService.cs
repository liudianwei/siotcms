using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class ApiParameterService : SortableTreeService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>, IApiParameterService, ISortableTreeService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>, IBaseService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>
{
	private readonly IApiParameterRepository _repository;

	private readonly IApiConfigRepository _apiConfigRepository;

	private readonly IGlobalParameterAdjustRepository _adjustRepository;

	private readonly IGlobalParameterService _globalParameterService;

	private readonly IParameterAttributeService _attributeService;

	public ApiParameterService(IApiParameterRepository repository, IMapper mapper, ILanguageRoot languageRoot, IApiConfigRepository apiConfigRepository, ILogger<ApiParameterService> logger, IGlobalParameterAdjustRepository adjustRepository, IGlobalParameterService globalParameterService, IParameterAttributeService attributeService)
		: base((IRepository<ApiParameter>)repository, mapper, languageRoot, (ILogger<SortableTreeService<ApiParameter, ApiParameterDto, ApiParameterCreateDto, ApiParameterUpdateDto>>)logger)
	{
		_repository = repository;
		_apiConfigRepository = apiConfigRepository;
		_adjustRepository = adjustRepository;
		_globalParameterService = globalParameterService;
		_attributeService = attributeService;
	}

	public async Task<ApiParametersAllDto> GetAllByApiAsync(Guid apiId)
	{
		ApiConfig apiConfig = await GetAndCheckApiConfigAsync(apiId).ConfigureAwait(continueOnCapturedContext: false);
		ApiParametersAllDto result = new ApiParametersAllDto();
		List<ApiParameter> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiId == apiId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		if (entities.Count == 0)
		{
			List<ApiParameterDto> list = new List<ApiParameterDto>();
			AddSystematicHeaders(list, apiConfig);
			result.RequestHeaders = list;
		}
		else
		{
			List<ApiParameterDto> list2 = (from e in entities
				where e.Position == ParameterPosition.Header && e.Request
				orderby e.Sort
				select Mapper.Map<ApiParameterDto>(e)).ToList();
			AddSystematicHeaders(list2, apiConfig);
			result.RequestHeaders = list2;
			result.PathVariables = (from e in entities
				where e.Position == ParameterPosition.Path && e.Request
				orderby e.Sort
				select Mapper.Map<ApiParameterDto>(e)).ToList();
			result.QueryParameters = (from e in entities
				where e.Position == ParameterPosition.Query && e.Request
				orderby e.Sort
				select Mapper.Map<ApiParameterDto>(e)).ToList();
			List<ApiParameter> requestBody = (from e in entities
				where e.Position == ParameterPosition.Body && e.Request
				orderby e.Sort
				select e).ToList();
			result.RequestBodyTree = GenerateChildrenNodes(requestBody, null, await _attributeService.GetByParameterIdsAsync(requestBody.Select((ApiParameter e) => e.Id)).ConfigureAwait(continueOnCapturedContext: false));
			List<ApiParameter> parameters = (from e in entities
				where e.Position == ParameterPosition.Body && !e.Request
				orderby e.Sort
				select e).ToList();
			result.ResponseBodyTree = GenerateChildrenNodes(parameters, null);
		}
		GlobalParameterQueryDto queryDto = new GlobalParameterQueryDto
		{
			ApiServiceId = apiConfig.ApiServiceId
		};
		List<GlobalParameterDto> globalParameters = (List<GlobalParameterDto>)(result.GlobalParameters = (await _globalParameterService.GetListAsync(queryDto).ConfigureAwait(continueOnCapturedContext: false)).ToList());
		if (globalParameters.Count > 0)
		{
			foreach (GlobalParameterAdjust adjustEntity in await EntityFrameworkQueryableExtensions.ToListAsync(from e in _adjustRepository.AsQueryable()
				where e.ApiId == apiId
				select e).ConfigureAwait(continueOnCapturedContext: false))
			{
				GlobalParameterDto globalParameterDto = globalParameters.FirstOrDefault((GlobalParameterDto e) => e.Id == adjustEntity.GlobalParameterId);
				if (globalParameterDto != null)
				{
					globalParameterDto.Enabled = adjustEntity.Enabled;
				}
			}
		}
		return result;
	}

	[Transactional]
	public async Task CopyFromApiAsync(Guid sourceApiId, Guid targetApiId)
	{
		List<ApiParameter> sourceEntities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiId == sourceApiId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		if (sourceEntities.Count == 0)
		{
			return;
		}
		List<ApiParameter> targetEntities = new List<ApiParameter>(sourceEntities.Count);
		foreach (ApiParameter item in sourceEntities.Where((ApiParameter e) => e.Position != ParameterPosition.Body).ToList())
		{
			ApiParameter apiParameter = new ApiParameter();
			Mapper.Map(item, apiParameter);
			apiParameter.Id = Guid.NewGuid();
			apiParameter.ApiId = targetApiId;
			targetEntities.Add(apiParameter);
		}
		List<ApiParameter> requestBodyParameters = sourceEntities.Where((ApiParameter e) => e.Position == ParameterPosition.Body && e.Request).ToList();
		List<Guid> parameterIds = requestBodyParameters.Select((ApiParameter e) => e.Id).ToList();
		IDictionary<Guid, IEnumerable<ParameterAttributeDto>> attributeMap = await _attributeService.GetByParameterIdsAsync(parameterIds).ConfigureAwait(continueOnCapturedContext: false);
		List<ParameterAttribute> targetAttributes = new List<ParameterAttribute>();
		CopyTreeParameters(targetEntities, requestBodyParameters, targetApiId, null, null, targetAttributes, attributeMap);
		List<ApiParameter> sourceEntities2 = sourceEntities.Where((ApiParameter e) => e.Position == ParameterPosition.Body && !e.Request).ToList();
		CopyTreeParameters(targetEntities, sourceEntities2, targetApiId, null, null);
		await _repository.AddRangeAsync(targetEntities).ConfigureAwait(continueOnCapturedContext: false);
		await _attributeService.CreateManyAsync(targetAttributes).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task DeleteByApiAsync(Guid apiId)
	{
		await DeleteManyAsync(await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiId == apiId
			select e).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	[Transactional]
	public async Task DeleteByApisAsync(IEnumerable<Guid> apiIds)
	{
		List<Guid> list = apiIds.ToList();
		if (list.Any())
		{
			await DeleteManyAsync(await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
				where list.Contains(e.ApiId)
				select e).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected override Expression<Func<ApiParameter, bool>> GetAllNodesFilter(ApiParameter entity)
	{
		return (ApiParameter e) => e.ApiId == entity.ApiId && e.Request == entity.Request && (int)e.Position == (int)entity.Position;
	}

	protected override Expression<Func<ApiParameter, bool>> GetSortableFilter(ApiParameter entity)
	{
		return (ApiParameter e) => e.ApiId == entity.ApiId && e.Request == entity.Request && (int)e.Position == (int)entity.Position && e.ParentId == entity.ParentId;
	}

	protected override async Task ValidateCreatingAsync(ApiParameterCreateDto dto)
	{
		ValidateDataType(dto.DataType, dto.Position);
		ApiConfig apiConfig = await GetAndCheckApiConfigAsync(dto.ApiId).ConfigureAwait(continueOnCapturedContext: false);
		await ValidateRawRequestBody(apiConfig, dto).ConfigureAwait(continueOnCapturedContext: false);
		await ValidateBodyRoot(apiConfig, dto).ConfigureAwait(continueOnCapturedContext: false);
		if (dto.ParentId.HasValue)
		{
			ApiParameter apiParameter = await _repository.FindAsync(dto.ParentId.Value).ConfigureAwait(continueOnCapturedContext: false);
			if (apiParameter == null)
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { dto.ParentId.Value }]);
			}
			if (apiParameter.ApiId != dto.ApiId || apiParameter.Request != dto.Request || apiParameter.Position != dto.Position)
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:ParentNotMatch", Array.Empty<object>()]);
			}
			if (!DataTypeHelper.Parse(apiParameter.DataType).IsComplexType())
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:DataTypeNotSupport", Array.Empty<object>()]);
			}
		}
	}

	protected override async Task ValidateCreatingManyAsync(ICollection<ApiParameterCreateDto> dtos)
	{
		if (dtos == null)
		{
			throw new ArgumentNullException("dtos");
		}
		if (dtos.Count == 0)
		{
			return;
		}
		foreach (ApiParameterCreateDto dto in dtos)
		{
			ValidateDataType(dto.DataType, dto.Position);
		}
		ApiParameterCreateDto apiParameterCreateDto = dtos.FirstOrDefault();
		await GetAndCheckApiConfigAsync(apiParameterCreateDto.ApiId).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task ValidateUpdatingAsync(ApiParameterUpdateDto dto, ApiParameter entity)
	{
		DataType dataType = DataTypeHelper.Parse(dto.DataType);
		ValidateDataType(dataType, entity.Position);
		if (entity.Position == ParameterPosition.Body)
		{
			DataType oldDataType = DataTypeHelper.Parse(entity.DataType);
			if (IsChangeToSimple(oldDataType, dataType) && await (from e in _repository.AsQueryable()
				where e.ParentId == entity.Id
				select e).CountAsync().ConfigureAwait(continueOnCapturedContext: false) > 0)
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:ChildrenExists", Array.Empty<object>()]);
			}
		}
	}

	private void ValidateDataType(string dataTypeString, ParameterPosition position)
	{
		DataType dataType = DataTypeHelper.Parse(dataTypeString);
		ValidateDataType(dataType, position);
	}

	private async Task ValidateRawRequestBody(ApiConfig apiConfig, ApiParameterCreateDto dto)
	{
		if ("text/plain".Equals(apiConfig.RequestContentType, StringComparison.OrdinalIgnoreCase) && dto.Position == ParameterPosition.Body && dto.Request)
		{
			if (DataTypeHelper.Parse(dto.DataType).IsComplexType())
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:DataTypeNotSupport", Array.Empty<object>()]);
			}
			if (await (from e in _repository.AsQueryable()
				where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request
				select e).CountAsync().ConfigureAwait(continueOnCapturedContext: false) > 0)
			{
				throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:RawCount", Array.Empty<object>()]);
			}
		}
	}

	private async Task ValidateBodyRoot(ApiConfig apiConfig, ApiParameterCreateDto dto)
	{
		if ((!"application/xml".Equals(apiConfig.RequestContentType, StringComparison.OrdinalIgnoreCase) && !"application/json".Equals(apiConfig.RequestContentType, StringComparison.OrdinalIgnoreCase)) || dto.ParentId.HasValue || dto.Position != ParameterPosition.Body || !dto.Request || await (from e in _repository.AsQueryable()
			where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request && e.ParentId == null
			select e).CountAsync().ConfigureAwait(continueOnCapturedContext: false) <= 0)
		{
			return;
		}
		throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:WrongRoot", Array.Empty<object>()]);
	}

	private void ValidateDataType(DataType dataType, ParameterPosition position)
	{
		if (position != ParameterPosition.Body && dataType.IsComplexType())
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:DataTypeNotSupport", Array.Empty<object>()]);
		}
	}

	private bool IsChangeToSimple(DataType oldDataType, DataType newDataType)
	{
		if (oldDataType == newDataType)
		{
			return false;
		}
		if (!oldDataType.IsComplexType())
		{
			return false;
		}
		return !newDataType.IsComplexType();
	}

	private IEnumerable<ApiParameterTreeNodeDto> GenerateChildrenNodes(List<ApiParameter> parameters, Guid? parentId, IDictionary<Guid, IEnumerable<ParameterAttributeDto>>? attributeMap = null)
	{
		List<ApiParameter> list = parameters.Where((ApiParameter e) =>
		{
			Guid? parentId2 = e.ParentId;
			Guid? guid = parentId;
			if (parentId2.HasValue != guid.HasValue)
			{
				return false;
			}
			return !parentId2.HasValue || parentId2.GetValueOrDefault() == guid.GetValueOrDefault();
		}).ToList();
		List<ApiParameterTreeNodeDto> list2 = new List<ApiParameterTreeNodeDto>();
		if (list.Count == 0)
		{
			return list2;
		}
		foreach (ApiParameter item in list)
		{
			ApiParameterTreeNodeDto apiParameterTreeNodeDto = Mapper.Map<ApiParameterTreeNodeDto>(item);
			apiParameterTreeNodeDto.Children = GenerateChildrenNodes(parameters, item.Id, attributeMap);
			list2.Add(apiParameterTreeNodeDto);
			if (attributeMap != null && attributeMap.TryGetValue(item.Id, out IEnumerable<ParameterAttributeDto> value))
			{
				apiParameterTreeNodeDto.Attributes = value;
			}
		}
		return list2;
	}

	private List<ApiParameterImportDto> FromStructJson(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return new List<ApiParameterImportDto>();
		}
		try
		{
			return JsonSerializer.Deserialize<List<ApiParameterImportDto>>(json) ?? new List<ApiParameterImportDto>();
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "Failed to deserialize json: {json}", json);
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:WrongJson", Array.Empty<object>()]);
		}
	}

	private void CopyTreeParameters(List<ApiParameter> targetEntities, List<ApiParameter> sourceEntities, Guid apiId, Guid? targetParentId, Guid? sourceParentId, List<ParameterAttribute>? targetAttributes = null, IDictionary<Guid, IEnumerable<ParameterAttributeDto>>? attributeMap = null)
	{
		List<ApiParameter> list = sourceEntities.Where((ApiParameter e) =>
		{
			Guid? parentId = e.ParentId;
			Guid? guid = sourceParentId;
			if (parentId.HasValue != guid.HasValue)
			{
				return false;
			}
			return !parentId.HasValue || parentId.GetValueOrDefault() == guid.GetValueOrDefault();
		}).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (ApiParameter item in list)
		{
			ApiParameter apiParameter = new ApiParameter();
			Mapper.Map(item, apiParameter);
			apiParameter.Id = Guid.NewGuid();
			apiParameter.ApiId = apiId;
			apiParameter.ParentId = targetParentId;
			targetEntities.Add(apiParameter);
			if (targetAttributes != null && attributeMap != null && attributeMap.TryGetValue(item.Id, out IEnumerable<ParameterAttributeDto> value))
			{
				foreach (ParameterAttributeDto item2 in value)
				{
					ParameterAttribute parameterAttribute = Mapper.Map<ParameterAttribute>(item2);
					parameterAttribute.Id = Guid.NewGuid();
					parameterAttribute.ParameterId = apiParameter.Id;
					targetAttributes.Add(parameterAttribute);
				}
			}
			CopyTreeParameters(targetEntities, sourceEntities, apiId, apiParameter.Id, item.Id, targetAttributes, attributeMap);
		}
	}

	private async Task<ApiConfig> GetAndCheckApiConfigAsync(Guid apiId)
	{
		return (await _apiConfigRepository.FindAsync(apiId).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new CMSArgumentException(Language["InterconnectionConfig:EntityNotFound", Array.Empty<object>()]);
	}

	private void AddSystematicHeaders(List<ApiParameterDto> headers, ApiConfig apiConfig)
	{
		ApiParameterDto apiParameterDto = new ApiParameterDto
		{
			Id = Guid.Empty,
			ApiId = apiConfig.Id,
			Name = "Content-Type",
			DataType = DataType.String.ToString().ToLower(),
			Value = "\"" + apiConfig.RequestContentType + "\"",
			Required = true,
			Position = ParameterPosition.Header,
			Request = true,
			Systematic = true,
			Disabled = false,
			Sort = 0
		};
		if (headers.FirstOrDefault((ApiParameterDto e) => "Content-Type".Equals(e.Name, StringComparison.OrdinalIgnoreCase)) != null)
		{
			apiParameterDto.Disabled = true;
		}
		headers.Insert(0, apiParameterDto);
	}

	[Transactional]
	public async Task SaveFromExcelAsync(Guid apiId, ApiConfigImportDto apiDto, bool isNewApi = true)
	{
		List<ApiParameterImportDto> queryParameters = FromStructJson(apiDto.QueryParameters);
		List<ApiParameterImportDto> pathVariables = FromStructJson(apiDto.PathVariables);
		List<ApiParameterImportDto> requestHeaders = FromStructJson(apiDto.RequestHeaders);
		List<ApiParameterImportDto> requestBody = FromStructJson(apiDto.RequestBody);
		List<ApiParameterImportDto> responseBody = FromStructJson(apiDto.ResponseBody);
		if (isNewApi)
		{
			await CreateFlatParametersAsync(apiId, requestHeaders, queryParameters, pathVariables).ConfigureAwait(continueOnCapturedContext: false);
			List<ApiParameter> creatingEntities = new List<ApiParameter>();
			List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, null, requestBody).ConfigureAwait(continueOnCapturedContext: false);
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, null, responseBody, isRequest: false).ConfigureAwait(continueOnCapturedContext: false);
			if (creatingEntities.Count > 0)
			{
				await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (creatingAttributes.Count > 0)
			{
				await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
			}
			return;
		}
		List<ApiParameter> existEntities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiId == apiId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		if (existEntities.Count == 0)
		{
			await CreateFlatParametersAsync(apiId, requestHeaders, queryParameters, pathVariables).ConfigureAwait(continueOnCapturedContext: false);
			List<ApiParameter> creatingEntities = new List<ApiParameter>();
			List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, null, requestBody).ConfigureAwait(continueOnCapturedContext: false);
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, null, responseBody, isRequest: false).ConfigureAwait(continueOnCapturedContext: false);
			if (creatingEntities.Count > 0)
			{
				await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (creatingAttributes.Count > 0)
			{
				await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		else
		{
			await SaveFlatParametersAsync(apiId, queryParameters, existEntities, ParameterPosition.Query).ConfigureAwait(continueOnCapturedContext: false);
			await SaveFlatParametersAsync(apiId, pathVariables, existEntities, ParameterPosition.Path).ConfigureAwait(continueOnCapturedContext: false);
			await SaveFlatParametersAsync(apiId, requestHeaders, existEntities, ParameterPosition.Header).ConfigureAwait(continueOnCapturedContext: false);
			await SaveTreeParametersAsync(apiId, requestBody, existEntities).ConfigureAwait(continueOnCapturedContext: false);
			await SaveTreeParametersAsync(apiId, responseBody, existEntities, isRequest: false).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task SaveRequestParameters(Guid apiId, IEnumerable<ApiParameterImportDto> headers, IEnumerable<ApiParameterImportDto> queryParameters, IEnumerable<ApiParameterImportDto> pathVariables, IEnumerable<ApiParameterImportDto> bodyParameters)
	{
		List<ApiParameter> existEntities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiId == apiId && e.Request
			select e).ConfigureAwait(continueOnCapturedContext: false);
		await _repository.DeleteRangeAsync(existEntities).ConfigureAwait(continueOnCapturedContext: false);
		List<Guid> parameterIds = (from e in existEntities
			where e.Position == ParameterPosition.Body
			select e.Id).ToList();
		await _attributeService.DeleteByParameterIdsAsync(parameterIds).ConfigureAwait(continueOnCapturedContext: false);
		List<ApiParameterImportDto> requestHeaders = headers.ToList();
		List<ApiParameterImportDto> queryParameters2 = queryParameters.ToList();
		List<ApiParameterImportDto> pathVariables2 = pathVariables.ToList();
		List<ApiParameterImportDto> bodyList = bodyParameters.ToList();
		await CreateFlatParametersAsync(apiId, requestHeaders, queryParameters2, pathVariables2).ConfigureAwait(continueOnCapturedContext: false);
		List<ApiParameter> creatingBodyEntities = new List<ApiParameter>();
		List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
		await CreateTreeParametersAsync(creatingBodyEntities, creatingAttributes, apiId, null, bodyList).ConfigureAwait(continueOnCapturedContext: false);
		if (creatingBodyEntities.Count > 0)
		{
			await _repository.AddRangeAsync(creatingBodyEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (creatingAttributes.Count > 0)
		{
			await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public IEnumerable<ApiParameterTreeNodeDto> DeserializeFromJson(ApiParameterQuickDeserializeDto dto)
	{
		List<ApiParameterImportDto> list = FromSampleJson(dto.Content, dto.Request);
		if (list.Count == 0)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:JsonEmpty", Array.Empty<object>()]);
		}
		List<ApiParameterImportDto> importDtos;
		if (dto.Override)
		{
			importDtos = list;
		}
		else
		{
			List<ApiParameterImportDto> list2 = dto.BodyTree.ToList();
			importDtos = ((list2.Count == 0) ? list : Merge(list2, list));
		}
		return FromImportTree(importDtos, null, dto.ApiId, dto.Request);
	}

	[Transactional]
	public async Task<IEnumerable<ApiParameterTreeNodeDto>> ImportFromJsonAsync(ApiParameterQuickImportDto dto)
	{
		await GetAndCheckApiConfigAsync(dto.ApiId).ConfigureAwait(continueOnCapturedContext: false);
		List<ApiParameterImportDto> treeNodes = FromSampleJson(dto.Content, dto.Request);
		if (treeNodes.Count == 0)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:JsonEmpty", Array.Empty<object>()]);
		}
		List<ApiParameter> entities = (from e in _repository.AsQueryable()
			where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request == dto.Request
			select e).ToList();
		if (!dto.Override)
		{
			await SaveTreeParametersAsync(dto.ApiId, treeNodes, entities, dto.Request).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			List<Guid> parameterIds = entities.Select((ApiParameter e) => e.Id).ToList();
			await _attributeService.DeleteByParameterIdsAsync(parameterIds).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			List<ApiParameter> creatingEntities = new List<ApiParameter>();
			List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, dto.ApiId, null, treeNodes, dto.Request).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
			await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
		}
		List<ApiParameter> parameters = (from e in _repository.AsQueryable()
			where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request == dto.Request
			orderby e.Sort
			select e).ToList();
		return GenerateChildrenNodes(parameters, null);
	}

	private async Task CreateFlatParametersAsync(Guid apiId, List<ApiParameterImportDto> requestHeaders, List<ApiParameterImportDto> queryParameters, List<ApiParameterImportDto> pathVariables)
	{
		List<ApiParameterCreateDto> list = new List<ApiParameterCreateDto>();
		IEnumerable<ApiParameterCreateDto> collection = requestHeaders.Select((ApiParameterImportDto e) => FromExcelDto(e, apiId, ParameterPosition.Header));
		list.AddRange(collection);
		IEnumerable<ApiParameterCreateDto> collection2 = queryParameters.Select((ApiParameterImportDto e) => FromExcelDto(e, apiId, ParameterPosition.Query));
		list.AddRange(collection2);
		IEnumerable<ApiParameterCreateDto> collection3 = pathVariables.Select((ApiParameterImportDto e) => FromExcelDto(e, apiId, ParameterPosition.Path));
		list.AddRange(collection3);
		await CreateManyAsync(list).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task SaveFlatParametersAsync(Guid apiId, List<ApiParameterImportDto> excelDtos, List<ApiParameter> allExistEntities, ParameterPosition position, bool isRequest = true)
	{
		if (excelDtos.Count == 0)
		{
			return;
		}
		List<ApiParameter> list = allExistEntities.Where((ApiParameter e) => e.Position == position && e.Request == isRequest).ToList();
		if (list.Count == 0)
		{
			IEnumerable<ApiParameterCreateDto> dtos = excelDtos.Select((ApiParameterImportDto e) => FromExcelDto(e, apiId, position, isRequest));
			await CreateManyAsync(dtos).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await SaveFlatParameters(apiId, excelDtos, list).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SaveFlatParameters(Guid apiId, List<ApiParameterImportDto> excelDtos, List<ApiParameter> existEntities)
	{
		Dictionary<string, int> nameCounts = new Dictionary<string, int>();
		List<ApiParameter> creatingEntities = new List<ApiParameter>();
		List<ApiParameter> updatingEntities = new List<ApiParameter>();
		ApiParameter firstEntity = existEntities[0];
		foreach (ApiParameterImportDto excelDto in excelDtos)
		{
			ApiParameterCreateDto createDto = FromExcelDto(excelDto, apiId, firstEntity.Position, firstEntity.Request);
			await ValidateCreatingAsync(createDto).ConfigureAwait(continueOnCapturedContext: false);
			List<ApiParameter> list = existEntities.Where((ApiParameter e) => e.Name == createDto.Name).ToList();
			if (list.Count == 0)
			{
				creatingEntities.Add(Mapper.Map<ApiParameter>(createDto));
				continue;
			}
			int valueOrDefault = nameCounts.GetValueOrDefault(createDto.Name, 0);
			nameCounts[createDto.Name] = valueOrDefault + 1;
			if (valueOrDefault >= list.Count)
			{
				creatingEntities.Add(Mapper.Map<ApiParameter>(createDto));
				continue;
			}
			ApiParameter entity = list[valueOrDefault];
			ApiParameterUpdateDto updateDto = Mapper.Map<ApiParameterUpdateDto>(createDto);
			updateDto.Id = entity.Id;
			await ValidateUpdatingAsync(updateDto, entity).ConfigureAwait(continueOnCapturedContext: false);
			Mapper.Map(updateDto, entity);
			updatingEntities.Add(entity);
		}
		if (creatingEntities.Count > 0)
		{
			await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (updatingEntities.Count > 0)
		{
			await _repository.UpdateRangeAsync(updatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task CreateTreeParametersAsync(List<ApiParameter> creatingEntities, List<ParameterAttribute> creatingAttributes, Guid apiId, Guid? parentId, List<ApiParameterImportDto> bodyParameters, bool isRequest = true)
	{
		int sort = 1;
		foreach (ApiParameterImportDto bodyParameter in bodyParameters)
		{
			ApiParameterCreateDto apiParameterCreateDto = FromExcelDto(bodyParameter, apiId, ParameterPosition.Body, isRequest, parentId);
			ApiParameter apiParameter = Mapper.Map<ApiParameter>(apiParameterCreateDto);
			apiParameter.Sort = sort++;
			apiParameter.Id = Guid.NewGuid();
			creatingEntities.Add(apiParameter);
			creatingAttributes.AddRange(CreatingAttributes(apiParameter, bodyParameter.Attributes));
			if (DataTypeHelper.Parse(apiParameterCreateDto.DataType).IsComplexType())
			{
				IEnumerable<ApiParameterImportDto> children = bodyParameter.Children;
				if (children != null)
				{
					List<ApiParameterImportDto> bodyParameters2 = children.ToList();
					await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, apiParameter.Id, bodyParameters2, isRequest).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
	}

	private async Task SaveTreeParametersAsync(Guid apiId, List<ApiParameterImportDto> bodyParameters, List<ApiParameter> allExistEntities, bool isRequest = true)
	{
		if (bodyParameters.Count == 0)
		{
			return;
		}
		List<ApiParameter> existEntities = allExistEntities.Where((ApiParameter e) => e.Position == ParameterPosition.Body && e.Request == isRequest).ToList();
		List<ApiParameter> creatingEntities = new List<ApiParameter>();
		List<ApiParameter> updatingEntities = new List<ApiParameter>();
		List<ApiParameter> deletingEntities = new List<ApiParameter>();
		List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
		if (existEntities.Count == 0)
		{
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, null, bodyParameters, isRequest).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			List<Guid> parameterIds = existEntities.Select((ApiParameter e) => e.Id).ToList();
			await _attributeService.DeleteByParameterIdsAsync(parameterIds).ConfigureAwait(continueOnCapturedContext: false);
			await SaveTreeParametersAsync(apiId, null, bodyParameters, existEntities, creatingEntities, updatingEntities, deletingEntities, creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (creatingEntities.Count > 0)
		{
			await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (updatingEntities.Count > 0)
		{
			await _repository.UpdateRangeAsync(updatingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (deletingEntities.Count > 0)
		{
			await _repository.DeleteRangeAsync(deletingEntities).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (creatingAttributes.Count > 0)
		{
			await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task SaveTreeParametersAsync(Guid apiId, Guid? parentId, List<ApiParameterImportDto> bodyParameters, List<ApiParameter> existEntities, List<ApiParameter> creatingEntities, List<ApiParameter> updatingEntities, List<ApiParameter> deletingEntities, List<ParameterAttribute> creatingAttributes)
	{
		Dictionary<string, int> nameCounts = new Dictionary<string, int>();
		ApiParameter firstEntity = existEntities[0];
		foreach (ApiParameterImportDto importDto in bodyParameters)
		{
			List<ApiParameter> list = existEntities.Where((ApiParameter e) =>
			{
				if (e.Name == importDto.Name)
				{
					Guid? parentId2 = e.ParentId;
					Guid? guid = parentId;
					if (parentId2.HasValue != guid.HasValue)
					{
						return false;
					}
					if (!parentId2.HasValue)
					{
						return true;
					}
					return parentId2.GetValueOrDefault() == guid.GetValueOrDefault();
				}
				return false;
			}).ToList();
			if (list.Count == 0)
			{
				List<ApiParameterImportDto> bodyParameters2 = new List<ApiParameterImportDto> { importDto };
				await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, parentId, bodyParameters2, firstEntity.Request).ConfigureAwait(continueOnCapturedContext: false);
				continue;
			}
			int valueOrDefault = nameCounts.GetValueOrDefault(importDto.Name, 0);
			nameCounts[importDto.Name] = valueOrDefault + 1;
			if (valueOrDefault >= list.Count)
			{
				List<ApiParameterImportDto> bodyParameters3 = new List<ApiParameterImportDto> { importDto };
				await CreateTreeParametersAsync(creatingEntities, creatingAttributes, apiId, parentId, bodyParameters3, firstEntity.Request).ConfigureAwait(continueOnCapturedContext: false);
				continue;
			}
			ApiParameter apiParameter = list[valueOrDefault];
			DataType oldDataType = DataTypeHelper.Parse(apiParameter.DataType);
			ApiParameterCreateDto source = FromExcelDto(importDto, apiId, firstEntity.Position, firstEntity.Request, parentId);
			ApiParameterUpdateDto apiParameterUpdateDto = Mapper.Map<ApiParameterUpdateDto>(source);
			apiParameterUpdateDto.Id = apiParameter.Id;
			Mapper.Map(apiParameterUpdateDto, apiParameter);
			updatingEntities.Add(apiParameter);
			creatingAttributes.AddRange(CreatingAttributes(apiParameter, importDto.Attributes));
			DataType dataType = DataTypeHelper.Parse(apiParameterUpdateDto.DataType);
			if (!dataType.IsComplexType())
			{
				if (IsChangeToSimple(oldDataType, dataType))
				{
					deletingEntities.AddRange(GetAllChildren(existEntities, apiParameter.Id));
				}
				continue;
			}
			IEnumerable<ApiParameterImportDto> children = importDto.Children;
			if (children != null)
			{
				List<ApiParameterImportDto> bodyParameters4 = children.ToList();
				await SaveTreeParametersAsync(apiId, apiParameter.Id, bodyParameters4, existEntities, creatingEntities, updatingEntities, deletingEntities, creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private ApiParameterCreateDto FromExcelDto(ApiParameterImportDto dto, Guid apiId, ParameterPosition position, bool request = true, Guid? parentId = null)
	{
		ApiParameterCreateDto apiParameterCreateDto = Mapper.Map<ApiParameterCreateDto>(dto);
		apiParameterCreateDto.ApiId = apiId;
		apiParameterCreateDto.Position = position;
		apiParameterCreateDto.Request = request;
		apiParameterCreateDto.ParentId = parentId;
		return apiParameterCreateDto;
	}

	private List<ApiParameterImportDto> FromSampleJson(string json, bool isRequest)
	{
		JsonElement element;
		try
		{
			element = (JsonElement)JsonSerializer.Deserialize<object>(json);
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "Failed to deserialize json: {json}", json);
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:WrongJson", Array.Empty<object>()]);
		}
		ApiParameterImportDto apiParameterImportDto = new ApiParameterImportDto();
		ConvertJsonElement(element, apiParameterImportDto, isRequest);
		apiParameterImportDto.Name = "ROOT";
		return new List<ApiParameterImportDto> { apiParameterImportDto };
	}

	private List<ApiParameterImportDto> ConvertToParameterTree(Dictionary<string, object?> dict, bool isRequest)
	{
		List<ApiParameterImportDto> list = new List<ApiParameterImportDto>();
		foreach (var (name, obj2) in dict)
		{
			ApiParameterImportDto apiParameterImportDto = new ApiParameterImportDto
			{
				Name = name,
				Required = true
			};
			if (obj2 == null)
			{
				apiParameterImportDto.DataType = DataType.String.ToString().ToLower();
				apiParameterImportDto.Value = string.Empty;
				apiParameterImportDto.Required = false;
			}
			else
			{
				if (!(obj2 is JsonElement element))
				{
					Logger.LogWarning("Unsupported json value of: {json}", obj2.ToString());
					continue;
				}
				ConvertJsonElement(element, apiParameterImportDto, isRequest);
			}
			list.Add(apiParameterImportDto);
		}
		return list;
	}

	private void ConvertJsonElement(JsonElement element, ApiParameterImportDto node, bool isRequest)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.True:
			node.DataType = DataType.Boolean.ToString().ToLower();
			if (isRequest)
			{
				node.Value = "true";
			}
			break;
		case JsonValueKind.False:
			node.DataType = DataType.Boolean.ToString().ToLower();
			if (isRequest)
			{
				node.Value = "false";
			}
			break;
		case JsonValueKind.Number:
		{
			string text = element.ToString();
			node.DataType = (text.Contains('.') ? DataType.Float.ToString().ToLower() : DataType.Int.ToString().ToLower());
			if (isRequest)
			{
				node.Value = $"{element}";
			}
			break;
		}
		case JsonValueKind.String:
			node.DataType = DataType.String.ToString().ToLower();
			if (isRequest)
			{
				node.Value = $"\"{element}\"";
			}
			break;
		case JsonValueKind.Object:
			node.DataType = DataType.Object.ToString().ToLower();
			node.Children = ConvertToParameterTree(((IEnumerable<JsonProperty>)element.EnumerateObject()).ToDictionary((Func<JsonProperty, string>)((JsonProperty p) => p.Name), (Func<JsonProperty, object>)((JsonProperty p) => p.Value)), isRequest);
			break;
		case JsonValueKind.Array:
			ConvertArrayElement(element, node, isRequest);
			break;
		default:
			node.DataType = DataType.String.ToString().ToLower();
			node.Required = false;
			break;
		}
	}

	private void ConvertArrayElement(JsonElement element, ApiParameterImportDto node, bool isRequest)
	{
		node.DataType = DataType.Array.ToString().ToLower();
		List<ApiParameterImportDto> list = (List<ApiParameterImportDto>)(node.Children = new List<ApiParameterImportDto>(1));
		ApiParameterImportDto apiParameterImportDto = new ApiParameterImportDto
		{
			Name = "ITEMS",
			Required = true
		};
		list.Add(apiParameterImportDto);
		JsonElement[] array = element.EnumerateArray().ToArray();
		if (array.Length == 0)
		{
			apiParameterImportDto.DataType = DataType.String.ToString().ToLower();
			apiParameterImportDto.Required = false;
		}
		else
		{
			JsonElement element2 = array[0];
			ConvertJsonElement(element2, apiParameterImportDto, isRequest);
		}
	}

	private List<TTreeDto> Merge<TTreeDto>(List<TTreeDto>? sourceTree, List<TTreeDto>? priorityTree) where TTreeDto : ApiParameterImportDto
	{
		List<TTreeDto> list = new List<TTreeDto>();
		if (priorityTree != null && priorityTree.Count > 0)
		{
			list.AddRange(priorityTree);
		}
		if (sourceTree == null || sourceTree.Count == 0)
		{
			return list;
		}
		if (priorityTree == null || priorityTree.Count == 0)
		{
			list.AddRange(sourceTree);
			return list;
		}
		Dictionary<string, TTreeDto> dictionary = priorityTree.ToDictionary((TTreeDto node) => node.Name);
		foreach (TTreeDto item in sourceTree)
		{
			if (dictionary.TryGetValue(item.Name, out var value))
			{
				value.Children = Merge(item.Children?.ToList(), value.Children?.ToList());
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<ApiParameterTreeNodeDto> FromImportTree(List<ApiParameterImportDto>? importDtos, Guid? parentId, Guid apiId, bool isRequest = true)
	{
		List<ApiParameterTreeNodeDto> list = new List<ApiParameterTreeNodeDto>();
		if (importDtos == null || importDtos.Count == 0)
		{
			return list;
		}
		foreach (ApiParameterImportDto importDto in importDtos)
		{
			ApiParameterTreeNodeDto apiParameterTreeNodeDto = Mapper.Map<ApiParameterTreeNodeDto>(importDto);
			apiParameterTreeNodeDto.Position = ParameterPosition.Body;
			apiParameterTreeNodeDto.Request = isRequest;
			apiParameterTreeNodeDto.ApiId = apiId;
			apiParameterTreeNodeDto.ParentId = parentId;
			apiParameterTreeNodeDto.Id = Guid.NewGuid();
			apiParameterTreeNodeDto.Children = FromImportTree(importDto.Children?.ToList(), apiParameterTreeNodeDto.Id, apiId, isRequest);
			list.Add(apiParameterTreeNodeDto);
		}
		return list;
	}

	public IEnumerable<ApiParameterTreeNodeDto> DeserializeFromXml(ApiParameterQuickDeserializeDto dto)
	{
		List<ApiParameterImportDto> list = FromSampleXml(dto.Content, dto.Request);
		List<ApiParameterImportDto> importDtos;
		if (dto.Override)
		{
			importDtos = list;
		}
		else
		{
			List<ApiParameterImportDto> list2 = dto.BodyTree.ToList();
			importDtos = ((list2.Count == 0) ? list : Merge(list2, list));
		}
		return FromImportTree(importDtos, null, dto.ApiId, dto.Request);
	}

	[Transactional]
	public async Task<IEnumerable<ApiParameterTreeNodeDto>> ImportFromXmlAsync(ApiParameterQuickImportDto dto)
	{
		await GetAndCheckApiConfigAsync(dto.ApiId).ConfigureAwait(continueOnCapturedContext: false);
		List<ApiParameterImportDto> treeNodes = FromSampleXml(dto.Content, dto.Request);
		List<ApiParameter> entities = (from e in _repository.AsQueryable()
			where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request == dto.Request
			select e).ToList();
		if (!dto.Override)
		{
			await SaveTreeParametersAsync(dto.ApiId, treeNodes, entities, dto.Request).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			List<Guid> parameterIds = entities.Select((ApiParameter e) => e.Id).ToList();
			await _attributeService.DeleteByParameterIdsAsync(parameterIds).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			List<ApiParameter> creatingEntities = new List<ApiParameter>();
			List<ParameterAttribute> creatingAttributes = new List<ParameterAttribute>();
			await CreateTreeParametersAsync(creatingEntities, creatingAttributes, dto.ApiId, null, treeNodes, dto.Request).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.AddRangeAsync(creatingEntities).ConfigureAwait(continueOnCapturedContext: false);
			await _attributeService.CreateManyAsync(creatingAttributes).ConfigureAwait(continueOnCapturedContext: false);
		}
		List<ApiParameter> responseBody = (from e in _repository.AsQueryable()
			where e.ApiId == dto.ApiId && (int)e.Position == 3 && e.Request == dto.Request
			orderby e.Sort
			select e).ToList();
		List<Guid> parameterIds2 = responseBody.Select((ApiParameter e) => e.Id).ToList();
		return GenerateChildrenNodes(responseBody, null, await _attributeService.GetByParameterIdsAsync(parameterIds2).ConfigureAwait(continueOnCapturedContext: false));
	}

	private List<ApiParameterImportDto> FromSampleXml(string xml, bool isRequest)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(xml);
		}
		catch (Exception exception)
		{
			Logger.LogWarning(exception, "解析XML失败");
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:WrongXml", Array.Empty<object>()]);
		}
		if (xmlDocument == null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiParameter:WrongXml", Array.Empty<object>()]);
		}
		ApiParameterImportDto item = ConvertToParameterTree(xmlDocument.DocumentElement, isRequest);
		return new List<ApiParameterImportDto> { item };
	}

	private ApiParameterImportDto ConvertToParameterTree(XmlElement element, bool isRequest)
	{
		ApiParameterImportDto apiParameterImportDto = new ApiParameterImportDto
		{
			Name = element.Name,
			DataType = DataType.String.ToString().ToLower(),
			Value = string.Empty,
			Required = false,
			AttributesEnabled = true
		};
		if (element.ChildNodes.Count == 0)
		{
			return apiParameterImportDto;
		}
		if (isRequest)
		{
			apiParameterImportDto.Attributes = ConvertAttributes(element);
		}
		List<XmlElement> childElements = GetChildElements(element);
		if (childElements.Count == 0)
		{
			XmlNode contentNode = GetContentNode(element);
			if (contentNode == null)
			{
				return apiParameterImportDto;
			}
			string text = ((contentNode.NodeType != XmlNodeType.CDATA) ? contentNode.InnerText : contentNode.OuterXml);
			TryParseValue(text, apiParameterImportDto, isRequest);
			apiParameterImportDto.Required = true;
			return apiParameterImportDto;
		}
		ConvertChildElements(apiParameterImportDto, childElements, isRequest);
		return apiParameterImportDto;
	}

	private ApiParameterImportDto ConvertArrayElement(XmlElement element, bool isRequest)
	{
		ApiParameterImportDto apiParameterImportDto = new ApiParameterImportDto
		{
			Name = element.Name,
			DataType = DataType.Array.ToString().ToLower(),
			Value = string.Empty,
			Required = true,
			AttributesEnabled = true
		};
		if (isRequest)
		{
			apiParameterImportDto.Attributes = ConvertAttributes(element);
		}
		ApiParameterImportDto apiParameterImportDto2 = new ApiParameterImportDto
		{
			Name = "ITEMS",
			DataType = DataType.String.ToString().ToLower(),
			Value = string.Empty,
			Required = true,
			AttributesEnabled = false
		};
		apiParameterImportDto.Children = new List<ApiParameterImportDto> { apiParameterImportDto2 };
		if (element.ChildNodes.Count == 0)
		{
			return apiParameterImportDto;
		}
		List<XmlElement> childElements = GetChildElements(element);
		if (childElements.Count == 0)
		{
			XmlNode contentNode = GetContentNode(element);
			if (contentNode == null)
			{
				return apiParameterImportDto;
			}
			string text = ((contentNode.NodeType != XmlNodeType.CDATA) ? contentNode.InnerText : contentNode.OuterXml);
			TryParseValue(text, apiParameterImportDto2, isRequest);
			apiParameterImportDto2.Required = true;
			return apiParameterImportDto;
		}
		ConvertChildElements(apiParameterImportDto2, childElements, isRequest);
		return apiParameterImportDto;
	}

	private void ConvertChildElements(ApiParameterImportDto parentDto, List<XmlElement> childElements, bool isRequest)
	{
		List<ApiParameterImportDto> list = (List<ApiParameterImportDto>)(parentDto.Children = new List<ApiParameterImportDto>());
		parentDto.Required = true;
		parentDto.DataType = DataType.Object.ToString().ToLower();
		XmlElement element = childElements[0];
		if (IsArray(element))
		{
			ApiParameterImportDto item = ConvertArrayElement(element, isRequest);
			list.Add(item);
			return;
		}
		foreach (XmlElement childElement in childElements)
		{
			ApiParameterImportDto item2 = ConvertToParameterTree(childElement, isRequest);
			list.Add(item2);
		}
	}

	private List<ParameterAttributeImportDto> ConvertAttributes(XmlElement element)
	{
		List<ParameterAttributeImportDto> list = new List<ParameterAttributeImportDto>();
		XmlAttributeCollection attributes = element.Attributes;
		if (attributes.Count == 0)
		{
			return list;
		}
		foreach (XmlAttribute item2 in attributes)
		{
			ParameterAttributeImportDto item = new ParameterAttributeImportDto
			{
				Name = item2.Name,
				Value = "\"" + item2.Value + "\""
			};
			list.Add(item);
		}
		return list;
	}

	private void TryParseValue(string text, ApiParameterImportDto dto, bool isRequest)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			string value = text;
			int result;
			float result2;
			if (text == "true" || text == "false")
			{
				dto.DataType = DataType.Boolean.ToString().ToLower();
			}
			else if (int.TryParse(text, out result))
			{
				dto.DataType = DataType.Int.ToString().ToLower();
			}
			else if (float.TryParse(text, out result2))
			{
				dto.DataType = DataType.Float.ToString().ToLower();
			}
			else
			{
				value = "\"" + text + "\"";
			}
			if (isRequest)
			{
				dto.Value = value;
			}
		}
	}

	private List<XmlElement> GetChildElements(XmlElement element)
	{
		List<XmlElement> list = new List<XmlElement>();
		foreach (XmlNode childNode in element.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				list.Add((XmlElement)childNode);
			}
		}
		return list;
	}

	private bool IsArray(XmlElement element)
	{
		XmlNode nextSibling = element.NextSibling;
		if (nextSibling == null)
		{
			return false;
		}
		return nextSibling.Name == element.Name;
	}

	private XmlNode? GetContentNode(XmlElement element)
	{
		foreach (XmlNode childNode in element.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Text || childNode.NodeType == XmlNodeType.CDATA || childNode.NodeType == XmlNodeType.EntityReference)
			{
				return childNode;
			}
		}
		return null;
	}

	private List<ParameterAttribute> CreatingAttributes(ApiParameter entity, IEnumerable<ParameterAttributeImportDto>? attributes)
	{
		List<ParameterAttribute> list = new List<ParameterAttribute>();
		if (attributes == null)
		{
			return list;
		}
		List<ParameterAttributeImportDto> list2 = attributes.ToList();
		if (list2.Count == 0)
		{
			return list;
		}
		int num = 1;
		foreach (ParameterAttributeImportDto item in list2)
		{
			ParameterAttribute parameterAttribute = Mapper.Map<ParameterAttribute>(item);
			parameterAttribute.Id = Guid.NewGuid();
			parameterAttribute.ParameterId = entity.Id;
			parameterAttribute.Sort = num++;
			list.Add(parameterAttribute);
		}
		return list;
	}
}
