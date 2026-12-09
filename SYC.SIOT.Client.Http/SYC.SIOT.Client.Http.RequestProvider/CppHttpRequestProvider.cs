using System;
using System.Threading;
using System.Threading.Tasks;

namespace SYC.SIOT.Client.Http.RequestProvider;

public class CppHttpRequestProvider : IHttpRequestProvider
{
	private int _maxReconnectCount = 2;

	private int _reconnectTimeout = 1000;

	private ISiotClientLogger _logger;

	private HttpSiotClientOptions _option;

	public CppHttpRequestProvider(HttpSiotClientOptions option, ISiotClientLogger logger, int maxReconnectCount = 2, int reconnectTimeout = 1000)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_option = option ?? throw new ArgumentNullException("option");
		_maxReconnectCount = Math.Max(0, maxReconnectCount);
		_reconnectTimeout = Math.Max(100, reconnectTimeout);
	}

	public async Task<string> PostAsync(string uri, string content, Guid? traceId = null)
	{
		return await PostAsync(uri, content, traceId?.ToString());
	}

	public async Task<string> PostAsync(string uri, string content, string traceId)
	{
		string text = null;
		int errorCode = -99;
		int num = 0;
		DateTime now = DateTime.Now;
		while (num <= _maxReconnectCount && errorCode != 0)
		{
			num++;
			if (traceId == null)
			{
				traceId = Guid.NewGuid().ToString();
			}
			string text2 = $"{traceId}_{Guid.NewGuid()}";
			try
			{
				uint num2 = Math.Max(1u, (uint)_option.Timeout.TotalSeconds);
				if (_logger.IsEnableTrace)
				{
					_logger.LogTrace($"POST -> {uri}    timeOut: {num2}{Environment.NewLine}traceId: {text2}{Environment.NewLine}request content: {content}");
				}
				else if (_logger.IsEnableInfo)
				{
					_logger.LogInfo($"POST -> {uri}    timeOut: {num2}{Environment.NewLine}traceId: {text2}");
				}
				text = SDKHttpHelper.Post(_option.Address + uri, text2, out errorCode, content, num2);
				if (_logger.IsEnableTrace)
				{
					_logger.LogTrace($"POST -> {uri}    start time: {now.ToString("yyyy-MM-dd HH:mm:ss fff")}    total: {(DateTime.Now - now).TotalMilliseconds}{Environment.NewLine}errorCode: {errorCode}{Environment.NewLine}traceId: {text2}{Environment.NewLine}response content: {text}");
				}
				else if (_logger.IsEnableInfo)
				{
					_logger.LogInfo($"POST -> {uri}    start time: {now.ToString("yyyy-MM-dd HH:mm:ss fff")}    total: {(DateTime.Now - now).TotalMilliseconds}{Environment.NewLine}errorCode: {errorCode}{Environment.NewLine}traceId: {text2}");
				}
			}
			finally
			{
				if (errorCode != 0)
				{
					if (_logger.IsEnableError)
					{
						_logger.LogError($"POST -> {uri}    traceId: {text2}\nerrorCode: {errorCode}, retry after {_reconnectTimeout}ms ");
					}
					Thread.Sleep(_reconnectTimeout);
				}
			}
		}
		return text ?? "";
	}
}
