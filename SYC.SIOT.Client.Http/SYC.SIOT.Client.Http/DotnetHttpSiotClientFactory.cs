using System.Net.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SYC.SIOT.Client.Http.RequestProvider;

namespace SYC.SIOT.Client.Http;

public class DotnetHttpSiotClientFactory
{
	private readonly ILogger _logger;

	public const string HttpSiotClientName = "Http.Siot.Client";

	public int MaxReconnectCount { get; set; } = 2;

	public int ReconnectTimeout { get; set; } = 1000;

	public HttpSiotClientOptions Options { get; }

	public IHttpClientFactory HttpClientFactory { get; }

	public DotnetHttpSiotClientFactory(IOptions<HttpSiotClientOptions> options, IHttpClientFactory httpClientFactory, ILogger<HttpSiotClient> logger)
	{
		_logger = logger;
		Options = options.Value;
		HttpClientFactory = httpClientFactory;
	}

	public HttpSiotClient CreateSiotClient(HttpClient httpClient)
	{
		DotnetSiotClientLogger logger = new DotnetSiotClientLogger(_logger);
		return new HttpSiotClient(Options.ApiVersion, new DotnetHttpRequestProvider(httpClient, logger, MaxReconnectCount, ReconnectTimeout), logger);
	}

	public HttpSiotClient CreateSiotClient(string httpName)
	{
		HttpClient httpClient = HttpClientFactory.CreateClient(httpName);
		return CreateSiotClient(httpClient);
	}

	public HttpSiotClient CreateSiotClient()
	{
		HttpClient httpClient = HttpClientFactory.CreateClient("Http.Siot.Client");
		return CreateSiotClient(httpClient);
	}
}
