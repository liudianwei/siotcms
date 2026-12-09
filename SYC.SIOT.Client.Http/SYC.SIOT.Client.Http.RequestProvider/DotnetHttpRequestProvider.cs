using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SYC.SIOT.Client.Http.RequestProvider;

public class DotnetHttpRequestProvider : IHttpRequestProvider
{
	private int _maxReconnectCount = 2;

	private int _reconnectTimeout = 1000;

	private ISiotClientLogger _logger;

	private readonly HttpClient _httpClient;

	public const string JsonMediaType = "application/json";

	public DotnetHttpRequestProvider(HttpClient httpClient, ISiotClientLogger logger = null, int maxReconnectCount = 2, int reconnectTimeout = 1000)
	{
		_httpClient = httpClient;
		_logger = logger;
		_maxReconnectCount = Math.Max(0, maxReconnectCount);
		_reconnectTimeout = Math.Max(100, reconnectTimeout);
	}

	public async Task<string> PostAsync(string uri, string content, Guid? traceId = null)
	{
		return await PostAsync(uri, content, traceId?.ToString());
	}

	public async Task<string> PostAsync(string uri, string content, string traceId)
	{
		HttpContent httpContent = null;
		Exception lastException = null;
		int reconnectCount = 0;
		DateTime start = DateTime.Now;
		while (reconnectCount <= _maxReconnectCount)
		{
			reconnectCount++;
			if (traceId == null)
			{
				traceId = Guid.NewGuid().ToString();
			}
			string traceIdStr = $"{traceId}_{Guid.NewGuid()}";
			string result;
			try
			{
				_ = 1;
				try
				{
					if (_logger != null && _logger.IsEnableTrace)
					{
						_logger.LogTrace($"POST -> {uri}    timeOut: {_httpClient.Timeout}{Environment.NewLine}traceId: {traceIdStr}{Environment.NewLine}request content: {content}");
					}
					else if (_logger != null && _logger.IsEnableInfo)
					{
						_logger.LogInfo($"POST -> {uri}    timeOut: {_httpClient.Timeout}{Environment.NewLine}traceId: {traceIdStr}");
					}
					if (!string.IsNullOrWhiteSpace(content))
					{
						httpContent = new StringContent(content, Encoding.UTF8, "application/json")
						{
							Headers = { { "traceId", traceIdStr } }
						};
					}
					using HttpResponseMessage response = await _httpClient.PostAsync(uri, httpContent);
					response.EnsureSuccessStatusCode();
					string text = await response.Content.ReadAsStringAsync();
					if (_logger != null && _logger.IsEnableTrace)
					{
						_logger?.LogTrace($"POST -> {uri}    start time: {start.ToString("yyyy-MM-dd HH:mm:ss fff")}    total: {(DateTime.Now - start).TotalMilliseconds}{Environment.NewLine}traceId: {traceIdStr}{Environment.NewLine}request content: {content}{Environment.NewLine}response content: {text}");
					}
					else if (_logger != null && _logger.IsEnableInfo)
					{
						_logger?.LogInfo($"POST -> {uri}    start time: {start.ToString("yyyy-MM-dd HH:mm:ss fff")}    total: {(DateTime.Now - start).TotalMilliseconds}{Environment.NewLine}traceId: {traceIdStr}");
					}
					result = text;
				}
				catch (Exception ex)
				{
					lastException = ex;
					if (_logger != null && _logger.IsEnableError)
					{
						_logger.LogError($"POST -> {uri}    traceId: {traceIdStr}\nex: {ex}, retry after {_reconnectTimeout}ms ");
					}
					continue;
				}
				return result;
			}
			finally
			{
				if (lastException != null)
				{
					await Task.Delay(_reconnectTimeout);
				}
				httpContent?.Dispose();
			}
			result = null;
		}
		throw lastException;
	}
}
