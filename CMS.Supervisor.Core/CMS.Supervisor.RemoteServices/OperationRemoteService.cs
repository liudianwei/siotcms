using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.RemoteServices.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.RemoteServices;

public class OperationRemoteService : IOperationRemoteService
{
	private static readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private readonly string _baseUrl;

	private readonly ILogger<OperationRemoteService> _logger;

	public OperationRemoteService(IConfiguration configuration, ILogger<OperationRemoteService> logger)
	{
		_baseUrl = configuration["RemoteServiceUrls:OperationServiceUrl"] ?? throw new ArgumentNullException("RemoteServiceUrls:OperationServiceUrl");
		_logger = logger;
	}

	public async Task<List<OnlineUpdateResDto>> GetListBySequence(AppType appType, VersionType versionType, string? fileVersion, long patchSequence = -1L)
	{
		using HttpClient httpClient = new HttpClient();
		httpClient.BaseAddress = new Uri(_baseUrl);
		httpClient.Timeout = TimeSpan.FromSeconds(5.0);
		try
		{
			string requestUri = $"/api/v1/online-update/list?appType={(int)appType}&versionType={(int)versionType}&fileVersion={fileVersion}&patchSequence={patchSequence}";
			HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(requestUri);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				return JsonSerializer.Deserialize<List<OnlineUpdateResDto>>(await httpResponseMessage.Content.ReadAsStringAsync(), _jsonSerializerOptions) ?? new List<OnlineUpdateResDto>();
			}
			throw new Exception("获取更新信息失败");
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return new List<OnlineUpdateResDto>();
		}
	}
}
