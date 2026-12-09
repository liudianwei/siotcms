using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CMS.Supervisor.Models;
using CMS.Supervisor.RemoteServices.Dtos;
using CMS.Supervisor.RemoteServices.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CMS.Supervisor.RemoteServices;

public class SiotVpnProxyService : ISiotVpnProxyService
{
	private readonly string _baseUrl;

	private readonly ILogger<OperationRemoteService> _logger;

	public SiotVpnProxyService(IConfiguration configuration, ILogger<OperationRemoteService> logger)
	{
		_baseUrl = configuration["RemoteServiceUrls:SiotVpnProxyServiceUrl"] ?? throw new ArgumentNullException("RemoteServiceUrls:SiotVpnProxyServiceUrl");
		_logger = logger;
	}

	public async Task<bool> GetConnectStatusAsync()
	{
		try
		{
			SiotRemoteStatusResDto siotRemoteStatusResDto = await PostAsync<SiotRemoteStatusResDto>("/v1/siot/vpnproxy/server/status");
			if (siotRemoteStatusResDto != null)
			{
				return siotRemoteStatusResDto.Code == 0;
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
		}
		return false;
	}

	public async Task<bool> UpdateRemoteStatusAsync(bool status)
	{
		int count = 0;
		while (count < 30)
		{
			count++;
			try
			{
				SiotRemoteStatusResDto siotRemoteStatusResDto = await PostAsync<SiotRemoteStatusReqDto, SiotRemoteStatusResDto>("/v1/siot/vpnproxy/softauth/status", new SiotRemoteStatusReqDto
				{
					Status = status
				});
				if (siotRemoteStatusResDto != null)
				{
					return siotRemoteStatusResDto.Code == 0;
				}
			}
			catch (Exception ex)
			{
				if (count == 30)
				{
					_logger.LogError(ex, ex.Message);
				}
			}
			if (count < 30)
			{
				await Task.Delay(TimeSpan.FromSeconds(1.0));
			}
		}
		return false;
	}

	public async Task<(bool, string?)> UpdateRemoteConfigAsync(bool enable, RemoteStartOptions? config = null)
	{
		if (enable && config == null)
		{
			throw new ArgumentNullException("config");
		}
		try
		{
			SiotRemoteConfig config2 = (enable ? new SiotRemoteConfig(config) : new SiotRemoteConfig
			{
				IsEnabled = false
			});
			SiotRemoteConfigResDto siotRemoteConfigResDto = await PostAsync<SiotRemoteConfigReqDto, SiotRemoteConfigResDto>("/v1/siot/vpnproxy/config/write", new SiotRemoteConfigReqDto(config2));
			if (siotRemoteConfigResDto == null)
			{
				return (false, "Response is empty");
			}
			return (siotRemoteConfigResDto.Code == 0, siotRemoteConfigResDto.Message);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, ex.Message);
			return (false, ex.Message);
		}
	}

	public async Task<TResponseDto?> PostAsync<TResponseDto>(string requestUri)
	{
		using HttpClient httpClient = new HttpClient();
		httpClient.BaseAddress = new Uri(_baseUrl);
		httpClient.Timeout = TimeSpan.FromSeconds(1.0);
		HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(requestUri, null);
		httpResponseMessage.EnsureSuccessStatusCode();
		TResponseDto val = await httpResponseMessage.Content.ReadFromJsonAsync<TResponseDto>();
		return (val != null) ? val : default(TResponseDto);
	}

	public async Task<TResponseDto?> PostAsync<TRequestDto, TResponseDto>(string requestUri, TRequestDto requestDto)
	{
		using HttpClient httpClient = new HttpClient();
		httpClient.BaseAddress = new Uri(_baseUrl);
		httpClient.Timeout = TimeSpan.FromSeconds(60.0);
		HttpResponseMessage httpResponseMessage = await httpClient.PostAsJsonAsync(requestUri, requestDto);
		httpResponseMessage.EnsureSuccessStatusCode();
		TResponseDto val = await httpResponseMessage.Content.ReadFromJsonAsync<TResponseDto>();
		return (val != null) ? val : default(TResponseDto);
	}
}
