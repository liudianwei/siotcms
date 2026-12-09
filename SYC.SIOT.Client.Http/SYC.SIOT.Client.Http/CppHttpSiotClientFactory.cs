using System;
using SYC.SIOT.Client.Http.RequestProvider;

namespace SYC.SIOT.Client.Http;

public class CppHttpSiotClientFactory
{
	private readonly ISiotClientLogger _logger;

	private int _maxReconnectCount = 2;

	private int _reconnectTimeout = 1000;

	public HttpSiotClientOptions Options { get; }

	public CppHttpSiotClientFactory(HttpSiotClientOptions option, ISiotClientLogger logger, int maxReconnectCount = 2, int reconnectTimeout = 1000)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		Options = option ?? throw new ArgumentNullException("option");
		_maxReconnectCount = maxReconnectCount;
		_reconnectTimeout = reconnectTimeout;
	}

	public HttpSiotClient CreateSiotClient()
	{
		return new HttpSiotClient(Options.ApiVersion, new CppHttpRequestProvider(Options, _logger, _maxReconnectCount, _reconnectTimeout), _logger);
	}
}
