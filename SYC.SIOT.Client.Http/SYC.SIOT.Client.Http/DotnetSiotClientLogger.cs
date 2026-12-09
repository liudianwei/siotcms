using System;
using Microsoft.Extensions.Logging;

namespace SYC.SIOT.Client.Http;

public class DotnetSiotClientLogger : ISiotClientLogger
{
	private readonly ILogger _logger;

	public bool IsEnableTrace => _logger.IsEnabled(LogLevel.Trace);

	public bool IsEnableInfo => _logger.IsEnabled(LogLevel.Information);

	public bool IsEnableWarn => _logger.IsEnabled(LogLevel.Warning);

	public bool IsEnableError => _logger.IsEnabled(LogLevel.Error);

	public DotnetSiotClientLogger(ILogger logger)
	{
		_logger = logger;
	}

	public void LogTrace(string message, params object[] args)
	{
		_logger.LogTrace(message, args);
	}

	public void LogInfo(string message, params object[] args)
	{
		_logger.LogInformation(message, args);
	}

	public void LogWarn(string message, params object[] args)
	{
		_logger.LogWarning(message, args);
	}

	public void LogWarn(Exception exception, string message, params object[] args)
	{
		_logger.LogWarning(exception, message, args);
	}

	public void LogError(string message, params object[] args)
	{
		_logger.LogError(message, args);
	}

	public void LogError(Exception exception, string message, params object[] args)
	{
		_logger.LogError(exception, message, args);
	}
}
