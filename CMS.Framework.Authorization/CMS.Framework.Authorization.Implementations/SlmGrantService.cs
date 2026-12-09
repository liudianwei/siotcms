using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Authorization.Models.DTOs;
using CMS.Framework.Authorization.Utils;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.Authorization.Implementations;

public sealed class SlmGrantService
{
	private static readonly string _directUriPrefix = "/dvc";

	private readonly ILogger<SlmGrantService> _logger;

	private readonly HttpClient _httpClient;

	public SlmGrantService(ILogger<SlmGrantService> logger, HttpClient httpClient)
	{
		_logger = logger;
		_httpClient = httpClient;
	}

	public async Task<SlmResponseDTO<DataCollectInfoData>> GetForDataCollectInfoAsync(string serialNumber)
	{
		string requestUri = "/open-platform/data-collect/networking?serialNumber=" + serialNumber;
		using HttpResponseMessage httpResponse = await _httpClient.GetAsync(requestUri);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmResponseDTO<DataCollectInfoData>>()) ?? throw new Exception("No response content");
	}

	[Obsolete]
	public async Task<SlmResponseDTO<DataCollectOnlineAuthData>> PostForDataCollectOnlineAuthAsync(string serialNumber, string edgeType)
	{
		string requestUri = "/open-platform/data-collect/grant-online";
		string content = JsonSerializer.Serialize(new { serialNumber, edgeType }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		using StringContent jsonContent = new StringContent(content, Encoding.UTF8, "application/json");
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(requestUri, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmResponseDTO<DataCollectOnlineAuthData>>()) ?? throw new Exception("No response content");
	}

	public async Task<SlmResponseDTO> PostForDataCollectInfoReportAsync(string serialNumber, bool isPermanent, DateTime expireTime, string authStatus, bool allowVpn, string vpnServerAddress, string vpnVerifyCode)
	{
		string requestUri = "/open-platform/data-collect/info-report";
		string content = JsonSerializer.Serialize(new
		{
			serialNumber = serialNumber,
			authStatus = authStatus,
			expireType = (isPermanent ? "2" : "1"),
			expireTime = new DateTimeOffset(expireTime.Date).ToUnixTimeMilliseconds(),
			allowVpn = allowVpn,
			vpnServerAddress = vpnServerAddress,
			vpnVerifyCode = vpnVerifyCode
		}, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		using StringContent jsonContent = new StringContent(content, Encoding.UTF8, "application/json");
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(requestUri, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmResponseDTO>()) ?? throw new Exception("No response content");
	}

	public async Task<SlmCheckResponseDTO<SecretKeyLicenseData, SecretKeyLicenseDataChecklist>> PostForSecretKeyLicenseAsync(string secretKey, string serialNumber, bool isUpdate)
	{
		string text = "/openapi/grant-cms/secret/" + (isUpdate ? "reset" : "bind");
		string text2 = JsonSerializer.Serialize(new { secretKey, serialNumber }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		string signature = SlmSignature.Sign(HttpMethod.Post, text2, text);
		using StringContent jsonContent = new StringContent(text2, Encoding.UTF8, "application/json");
		SetHeaders(jsonContent.Headers, signature);
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(_directUriPrefix + text, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmCheckResponseDTO<SecretKeyLicenseData, SecretKeyLicenseDataChecklist>>()) ?? throw new Exception("No response content");
	}

	public async Task<SlmResponseDTO> PostForSecretKeyLicenseReleaseAsync(string secretKey, string serialNumber)
	{
		string text = "/openapi/grant-cms/secret/unbind";
		string text2 = JsonSerializer.Serialize(new { secretKey, serialNumber }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		string signature = SlmSignature.Sign(HttpMethod.Post, text2, text);
		using StringContent jsonContent = new StringContent(text2, Encoding.UTF8, "application/json");
		SetHeaders(jsonContent.Headers, signature);
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(_directUriPrefix + text, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmResponseDTO>()) ?? throw new Exception("No response content");
	}

	public async Task<SlmCheckResponseDTO<DongleLicenseData, DongleLicenseDataChecklist>> PostForDongleLicenseAsync(string dongleSerialNumber, string serialNumber)
	{
		string text = "/openapi/grant-cms/securityDongle/reset";
		string text2 = JsonSerializer.Serialize(new
		{
			secretKey = dongleSerialNumber,
			serialNumber = serialNumber
		}, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		string signature = SlmSignature.Sign(HttpMethod.Post, text2, text);
		using StringContent jsonContent = new StringContent(text2, Encoding.UTF8, "application/json");
		SetHeaders(jsonContent.Headers, signature);
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(_directUriPrefix + text, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmCheckResponseDTO<DongleLicenseData, DongleLicenseDataChecklist>>()) ?? throw new Exception("No response content");
	}

	public async Task<SlmResponseDTO> PostGrantResultAsync(string? bizId, int code, string msg, string serialNumber)
	{
		string text = "/openapi/grant-cms/grant/result";
		string text2 = JsonSerializer.Serialize(new { bizId, code, msg, serialNumber }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
		string signature = SlmSignature.Sign(HttpMethod.Post, text2, text);
		using StringContent jsonContent = new StringContent(text2, Encoding.UTF8, "application/json");
		SetHeaders(jsonContent.Headers, signature);
		using HttpResponseMessage httpResponse = await _httpClient.PostAsync(_directUriPrefix + text, jsonContent);
		httpResponse.EnsureSuccessStatusCode();
		return (await httpResponse.Content.ReadFromJsonAsync<SlmResponseDTO>()) ?? throw new Exception("No response content");
	}

	public async Task<bool> TestNetworkAsync()
	{
		try
		{
			Ping pingSender = new Ping();
			try
			{
				return (await pingSender.SendPingAsync(_httpClient.BaseAddress?.DnsSafeHost.ToString() ?? string.Empty, 10000)).Status == IPStatus.Success;
			}
			finally
			{
				((IDisposable)pingSender)?.Dispose();
			}
		}
		catch
		{
			return false;
		}
	}

	private void SetHeaders(HttpContentHeaders headers, string signature)
	{
		headers.TryAddWithoutValidation("X-Ca-Key", "297881422e36b560a7c5015a7dbee770");
		headers.TryAddWithoutValidation("X-Ca-Signature", signature);
		headers.TryAddWithoutValidation("X-Ca-Nonce", Guid.NewGuid().ToString());
		headers.TryAddWithoutValidation("X-Ca-Timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString());
	}
}
