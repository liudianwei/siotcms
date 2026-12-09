using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Models.Enums.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class ApiConfigService : SortableBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>, IApiConfigService, ISortableBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>, IBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>
{
	private const string DefaultApiName = "API";

	private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private readonly IApiConfigRepository _repository;

	private readonly IApiServiceConfigRepository _apiServiceConfigRepository;

	private readonly IApiParameterService _apiParameterService;

	private readonly IGlobalParameterService _globalParameterService;

	private readonly IGlobalParameterAdjustRepository _adjustRepository;

	public ApiConfigService(IApiConfigRepository repository, IMapper mapper, ILanguageRoot languageRoot, IApiServiceConfigRepository apiServiceConfigRepository, ILogger<ApiConfigService> logger, IApiParameterService apiParameterService, IGlobalParameterService globalParameterService, IGlobalParameterAdjustRepository adjustRepository)
		: base((IRepository<ApiConfig>)repository, mapper, languageRoot, (ILogger<SortableBaseService<ApiConfig, ApiConfigDto, ApiConfigCreateDto, ApiConfigUpdateDto>>)logger)
	{
		_repository = repository;
		_apiServiceConfigRepository = apiServiceConfigRepository;
		_apiParameterService = apiParameterService;
		_globalParameterService = globalParameterService;
		_adjustRepository = adjustRepository;
	}

	[Transactional]
	public async Task<ApiConfigDto> CopyAsync(Guid id)
	{
		ApiConfig source = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		ApiConfig entity = Mapper.Map<ApiConfig>(source);
		entity.Id = Guid.NewGuid();
		ApiConfig apiConfig = entity;
		apiConfig.Sort = await GetNextSort(entity).ConfigureAwait(continueOnCapturedContext: false);
		apiConfig = entity;
		apiConfig.Name = await GetNextName(entity).ConfigureAwait(continueOnCapturedContext: false);
		await _repository.AddAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		await _apiParameterService.CopyFromApiAsync(id, entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<ApiConfigDto>(entity);
	}

	[Transactional]
	public async Task<IEnumerable<ApiConfigDto>> UpdateFromExcelAsync(Guid apiServiceId, IEnumerable<ApiConfigImportDto> dtos)
	{
		List<ApiConfigImportDto> list = dtos.ToList();
		if (list.Count == 0)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiConfig:EmptyRow", Array.Empty<object>()]);
		}
		List<ApiConfigDto> result = new List<ApiConfigDto>();
		foreach (ApiConfigImportDto item in list)
		{
			if (!string.IsNullOrWhiteSpace(item.Name))
			{
				result.Add(await SaveFromExcelAsync(apiServiceId, item).ConfigureAwait(continueOnCapturedContext: false));
			}
		}
		return result;
	}

	[Transactional]
	public async Task<ApiConfigDto> SaveRequestAsync(ApiConfigRequestSaveDto dto)
	{
		ApiConfigDto result = await UpdateAsync(dto).ConfigureAwait(continueOnCapturedContext: false);
		await AdjustGlobalParameterEnables(result.Id, dto.GlobalParameters).ConfigureAwait(continueOnCapturedContext: false);
		await _apiParameterService.SaveRequestParameters(result.Id, dto.RequestHeaders, dto.QueryParameters, dto.PathVariables, dto.RequestBodyTree).ConfigureAwait(continueOnCapturedContext: false);
		return result;
	}

	public async Task<IEnumerable<ApiConfigDto>> GetListAsync(ApiConfigQueryDto queryDto)
	{
		string keyword = queryDto.Keyword?.Trim();
		List<ApiConfig> source = await EntityFrameworkQueryableExtensions.ToListAsync(_repository.AsQueryable().WhereIf(queryDto.ApiServiceId.HasValue, (ApiConfig e) => e.ApiServiceId == queryDto.ApiServiceId).WhereIf(keyword != null && keyword.Length > 0, (ApiConfig e) => e.Name.Contains(keyword) || e.Description.Contains(keyword) || e.Url.Contains(keyword))
			.WhereIf(queryDto.Methods != null && queryDto.Methods.Count > 0, (ApiConfig e) => queryDto.Methods.Contains(e.Method))
			.OrderBy(OrderBySelector)).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<ApiConfigDto>>(source);
	}

	public async Task<IEnumerable<ApiConfigImportDto>> GetExcelListAsync(IEnumerable<Guid> ids)
	{
		List<ApiConfigImportDto> dtos = new List<ApiConfigImportDto>();
		List<Guid> idList = ids.ToList();
		if (!idList.Any())
		{
			return dtos;
		}
		foreach (ApiConfig item in await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where idList.Contains(e.Id)
			select e).ConfigureAwait(continueOnCapturedContext: false))
		{
			List<ApiConfigImportDto> list = dtos;
			list.Add(await ToExcelDto(item).ConfigureAwait(continueOnCapturedContext: false));
		}
		return dtos;
	}

	public async Task<IEnumerable<ApiConfigImportDto>> GetExcelListByApiServiceAsync(Guid apiServiceId)
	{
		List<ApiConfig> list = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiServiceId == apiServiceId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		List<ApiConfigImportDto> dtos = new List<ApiConfigImportDto>();
		foreach (ApiConfig item in list)
		{
			List<ApiConfigImportDto> list2 = dtos;
			list2.Add(await ToExcelDto(item).ConfigureAwait(continueOnCapturedContext: false));
		}
		return dtos;
	}

	[Transactional]
	public async Task DeleteByApiServiceAsync(Guid apiServiceId)
	{
		List<ApiConfig> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable()
			where e.ApiServiceId == apiServiceId
			select e).ConfigureAwait(continueOnCapturedContext: false);
		if (entities.Any())
		{
			await ValidateDeletingManyAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			await _repository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
			await _apiParameterService.DeleteByApisAsync(entities.Select((ApiConfig e) => e.Id).ToList()).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task AdjustGlobalParameterEnabledAsync(Guid id, Guid globalParameterId, bool enabled)
	{
		ApiConfig apiConfig = await GetAndCheckExistsAsync(id).ConfigureAwait(continueOnCapturedContext: false);
		GlobalParameterDto globalParameterDto = await _globalParameterService.GetOneAsync(globalParameterId).ConfigureAwait(continueOnCapturedContext: false);
		if (globalParameterDto == null || globalParameterDto.ApiServiceId != apiConfig.ApiServiceId)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { globalParameterId }]);
		}
		GlobalParameterAdjust globalParameterAdjust = await (from e in _adjustRepository.AsQueryable()
			where e.ApiId == id && e.GlobalParameterId == globalParameterId
			orderby e.CreateTime
			select e).FirstOrDefaultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (globalParameterAdjust == null)
		{
			globalParameterAdjust = new GlobalParameterAdjust
			{
				ApiId = id,
				GlobalParameterId = globalParameterId,
				Enabled = enabled
			};
			await _adjustRepository.AddAsync(globalParameterAdjust).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (globalParameterAdjust.Enabled != enabled)
		{
			globalParameterAdjust.Enabled = enabled;
			await _adjustRepository.UpdateAsync(globalParameterAdjust).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	[Transactional]
	public async Task<ApiConfigDto> CreateEmptyAsync(Guid apiServiceId)
	{
		await ValidateApiService(apiServiceId).ConfigureAwait(continueOnCapturedContext: false);
		ApiConfig apiConfig = new ApiConfig
		{
			Name = "API",
			Url = "/",
			ApiServiceId = apiServiceId,
			Method = HttpMethod.Get,
			RequestContentType = "multipart/form-data",
			Mocked = false
		};
		ApiConfig apiConfig2 = apiConfig;
		apiConfig2.Sort = await GetNextSort(new ApiConfig
		{
			ApiServiceId = apiServiceId
		}).ConfigureAwait(continueOnCapturedContext: false);
		apiConfig.ResponseContentType = "application/json";
		ApiConfig entity = apiConfig;
		entity.Name = await GetNextName(entity).ConfigureAwait(continueOnCapturedContext: false);
		entity = await _repository.AddAsync(entity).ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<ApiConfigDto>(entity);
	}

	protected override Expression<Func<ApiConfig, bool>> GetSortableFilter(ApiConfig entity)
	{
		return (ApiConfig e) => e.ApiServiceId == entity.ApiServiceId;
	}

	protected override async Task ValidateCreatingAsync(ApiConfigCreateDto dto)
	{
		await ValidateApiService(dto.ApiServiceId).ConfigureAwait(continueOnCapturedContext: false);
		if (await _repository.AsQueryable().FirstOrDefaultAsync((ApiConfig e) => e.Name == dto.Name && e.ApiServiceId == dto.ApiServiceId).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiConfig:NameExists", Array.Empty<object>()]);
		}
	}

	protected override Task BeforeCreateAsync(ApiConfig entity, ApiConfigCreateDto dto)
	{
		InitializeRequestContentType(entity);
		return base.BeforeCreateAsync(entity, dto);
	}

	protected override async Task ValidateUpdatingAsync(ApiConfigUpdateDto dto, ApiConfig entity)
	{
		if (string.IsNullOrWhiteSpace(dto.Name))
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiConfig:NameRequired", Array.Empty<object>()]);
		}
		if (entity.Name != dto.Name && await _repository.AsQueryable().FirstOrDefaultAsync((ApiConfig e) => e.Name == dto.Name && e.ApiServiceId == entity.ApiServiceId && e.Id != entity.Id).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiConfig:NameExists", Array.Empty<object>()]);
		}
	}

	protected override Task BeforeUpdateAsync(ApiConfig entity, ApiConfigUpdateDto dto)
	{
		InitializeRequestContentType(entity);
		return base.BeforeUpdateAsync(entity, dto);
	}

	protected override async Task OnDeleteAsync(ApiConfig entity)
	{
		await _apiParameterService.DeleteByApiAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameterAdjust> entities = await GetAdjusts(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		await _adjustRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task OnDeleteManyAsync(ICollection<ApiConfig> entities)
	{
		List<Guid> apiIds = entities.Select((ApiConfig e) => e.Id).ToList();
		await _apiParameterService.DeleteByApisAsync(apiIds).ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameterAdjust> entities2 = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _adjustRepository.AsQueryable()
			where apiIds.Contains(e.ApiId)
			select e).ConfigureAwait(continueOnCapturedContext: false);
		await _adjustRepository.DeleteRangeAsync(entities2).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<List<GlobalParameterAdjust>> GetAdjusts(Guid apiId)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from e in _adjustRepository.AsQueryable()
			where e.ApiId == apiId
			select e).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task ValidateApiService(Guid apiServiceId)
	{
		if (await _apiServiceConfigRepository.FindAsync(apiServiceId).ConfigureAwait(continueOnCapturedContext: false) == null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:EntityNotFound", new object[1] { apiServiceId }]);
		}
	}

	private async Task<ApiConfigDto> SaveFromExcelAsync(Guid apiServiceId, ApiConfigImportDto dto)
	{
		bool isNewApi = false;
		ApiConfig apiConfig = await _repository.AsQueryable().FirstOrDefaultAsync((ApiConfig e) => e.Name == dto.Name && e.ApiServiceId == apiServiceId).ConfigureAwait(continueOnCapturedContext: false);
		ApiConfigDto result;
		if (apiConfig == null)
		{
			ApiConfigCreateDto apiConfigCreateDto = Mapper.Map<ApiConfigCreateDto>(dto);
			apiConfigCreateDto.ApiServiceId = apiServiceId;
			result = await CreateAsync(apiConfigCreateDto).ConfigureAwait(continueOnCapturedContext: false);
			isNewApi = true;
		}
		else
		{
			ApiConfigUpdateDto apiConfigUpdateDto = Mapper.Map<ApiConfigUpdateDto>(dto);
			apiConfigUpdateDto.Id = apiConfig.Id;
			result = await UpdateAsync(apiConfig, apiConfigUpdateDto).ConfigureAwait(continueOnCapturedContext: false);
		}
		await _apiParameterService.SaveFromExcelAsync(result.Id, dto, isNewApi).ConfigureAwait(continueOnCapturedContext: false);
		return result;
	}

	private async Task<string> GetNextName(ApiConfig source)
	{
		string sourceName = source.Name;
		if (string.IsNullOrWhiteSpace(sourceName))
		{
			return string.Empty;
		}
		string numberSuffix = GetNumberSuffix(sourceName);
		string prefix = GetNamePrefix(sourceName);
		List<ApiConfig> list = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _repository.AsQueryable().Where(GetSortableFilter(source))
			where e.Name.StartsWith(prefix)
			select e).ConfigureAwait(continueOnCapturedContext: false);
		if (list.Count == 0 && numberSuffix.Length == 0)
		{
			return sourceName + "1";
		}
		int num = ((numberSuffix.Length != 0) ? int.Parse(numberSuffix) : 0);
		foreach (ApiConfig item in list)
		{
			if (int.TryParse(item.Name.Substring(prefix.Length, item.Name.Length - prefix.Length), out var result) && result > num)
			{
				num = result;
			}
		}
		string text = (num + 1).ToString().PadLeft(numberSuffix.Length, '0');
		return prefix + text;
	}

	private static string GetNamePrefix(string name)
	{
		string numberSuffix = GetNumberSuffix(name);
		if (numberSuffix.Length == 0)
		{
			return name;
		}
		return name.Substring(0, name.Length - numberSuffix.Length);
	}

	private static string GetNumberSuffix(string name)
	{
		int num = name.Length - 1;
		while (num >= 0 && char.IsDigit(name[num]))
		{
			num--;
		}
		return name.Substring(num + 1);
	}

	private async Task<ApiConfigImportDto> ToExcelDto(ApiConfig entity)
	{
		ApiConfigImportDto dto = Mapper.Map<ApiConfigImportDto>(entity);
		ApiParametersAllDto apiParametersAllDto = await _apiParameterService.GetAllByApiAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		IEnumerable<ApiParameterImportDto> value = Mapper.Map<IEnumerable<ApiParameterImportDto>>(apiParametersAllDto.QueryParameters);
		dto.QueryParameters = JsonSerializer.Serialize(value, SerializerOptions);
		IEnumerable<ApiParameterImportDto> value2 = Mapper.Map<IEnumerable<ApiParameterImportDto>>(apiParametersAllDto.PathVariables);
		dto.PathVariables = JsonSerializer.Serialize(value2, SerializerOptions);
		IEnumerable<ApiParameterImportDto> value3 = Mapper.Map<IEnumerable<ApiParameterImportDto>>(apiParametersAllDto.RequestHeaders.Where((ApiParameterDto e) => !e.Systematic));
		dto.RequestHeaders = JsonSerializer.Serialize(value3, SerializerOptions);
		IEnumerable<ApiParameterImportDto> value4 = Mapper.Map<IEnumerable<ApiParameterImportDto>>(apiParametersAllDto.RequestBodyTree);
		dto.RequestBody = JsonSerializer.Serialize(value4, SerializerOptions);
		IEnumerable<ApiParameterImportDto> value5 = Mapper.Map<IEnumerable<ApiParameterImportDto>>(apiParametersAllDto.ResponseBodyTree);
		dto.ResponseBody = JsonSerializer.Serialize(value5, SerializerOptions);
		return dto;
	}

	private async Task AdjustGlobalParameterEnables(Guid id, IEnumerable<GlobalParameterFullSaveDto> globalParameters)
	{
		List<GlobalParameterAdjust> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from e in _adjustRepository.AsQueryable()
			where e.ApiId == id
			select e).ConfigureAwait(continueOnCapturedContext: false);
		await _adjustRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
		List<GlobalParameterAdjust> list = new List<GlobalParameterAdjust>();
		foreach (GlobalParameterFullSaveDto globalParameter in globalParameters)
		{
			list.Add(new GlobalParameterAdjust
			{
				ApiId = id,
				GlobalParameterId = globalParameter.Id.Value,
				Enabled = globalParameter.Enabled
			});
		}
		await _adjustRepository.AddRangeAsync(list).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void InitializeRequestContentType(ApiConfig entity)
	{
		if ((entity.Method == HttpMethod.Post || entity.Method == HttpMethod.Put) && string.IsNullOrWhiteSpace(entity.RequestContentType))
		{
			entity.RequestContentType = "multipart/form-data";
		}
	}
}
