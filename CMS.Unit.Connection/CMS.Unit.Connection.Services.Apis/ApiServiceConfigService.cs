using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Entities.Apis;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Connection.Services.Apis;

public class ApiServiceConfigService : BaseService<ApiServiceConfig, ApiServiceConfigDto, ApiServiceConfigCreateDto, ApiServiceConfigUpdateDto>, IApiServiceConfigService, IBaseService<ApiServiceConfig, ApiServiceConfigDto, ApiServiceConfigCreateDto, ApiServiceConfigUpdateDto>
{
	private readonly IApiServiceConfigRepository _serviceConfigRepository;

	private readonly IHttpClientFactory _httpClientFactory;

	private IApiConfigService _apiConfigService;

	private IGlobalParameterService _globalParameterService;

	protected override Expression<Func<ApiServiceConfig, object>> OrderBySelector => (ApiServiceConfig e) => e.Sort;

	public ApiServiceConfigService(IApiServiceConfigRepository repository, IMapper mapper, ILanguageRoot languageRoot, ILogger<ApiServiceConfigService> logger, IHttpClientFactory httpClientFactory, IApiConfigService apiConfigService, IGlobalParameterService globalParameterService)
		: base((IRepository<ApiServiceConfig>)repository, mapper, languageRoot, (ILogger<BaseService<ApiServiceConfig, ApiServiceConfigDto, ApiServiceConfigCreateDto, ApiServiceConfigUpdateDto>>)logger)
	{
		_serviceConfigRepository = repository;
		_httpClientFactory = httpClientFactory;
		_apiConfigService = apiConfigService;
		_globalParameterService = globalParameterService;
	}

	public async Task<IEnumerable<ApiServiceConfigDto>> GetEnabledListAsync()
	{
		List<ApiServiceConfig> source = await (from e in _serviceConfigRepository.AsQueryable()
			where e.Enabled
			select e).OrderBy(OrderBySelector).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
		return Mapper.Map<IEnumerable<ApiServiceConfigDto>>(source);
	}

	public async Task<bool> TestConnectionAsync(ApiServiceConfigCreateDto dto)
	{
		using HttpClient client = _httpClientFactory.CreateClient();
		try
		{
			HttpResponseMessage httpResponseMessage = await client.GetAsync(dto.Url).ConfigureAwait(continueOnCapturedContext: false);
			Logger.LogDebug("StatusCode: {0}", httpResponseMessage.StatusCode);
		}
		catch (Exception exception)
		{
			Logger.LogInformation(exception, "Test connection failed");
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiServiceConfig:ConnectingFailed", Array.Empty<object>()]);
		}
		return true;
	}

	protected override async Task BeforeCreateAsync(ApiServiceConfig entity, ApiServiceConfigCreateDto dto)
	{
		entity.Enabled = true;
		entity.Sort = await GetNextSortAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	protected override async Task ValidateCreatingAsync(ApiServiceConfigCreateDto dto)
	{
		if (await _serviceConfigRepository.FindByNameAsync(dto.Name).ConfigureAwait(continueOnCapturedContext: false) != null)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiServiceConfig:NameExists", Array.Empty<object>()]);
		}
	}

	protected override async Task ValidateUpdatingAsync(ApiServiceConfigUpdateDto dto, ApiServiceConfig entity)
	{
		ApiServiceConfig apiServiceConfig = await _serviceConfigRepository.FindByNameAsync(dto.Name).ConfigureAwait(continueOnCapturedContext: false);
		if (apiServiceConfig != null && apiServiceConfig.Id != dto.Id)
		{
			throw new CMSArgumentException(Language["InterconnectionConfig:ApiServiceConfig:NameExists", Array.Empty<object>()]);
		}
	}

	protected override async Task OnDeleteAsync(ApiServiceConfig entity)
	{
		await _apiConfigService.DeleteByApiServiceAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
		await _globalParameterService.DeleteByApiServiceAsync(entity.Id).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<int> GetNextSortAsync()
	{
		ApiServiceConfig apiServiceConfig = await _serviceConfigRepository.GetMaxSortAsync().ConfigureAwait(continueOnCapturedContext: false);
		return (apiServiceConfig != null) ? (apiServiceConfig.Sort + 1) : 0;
	}
}
