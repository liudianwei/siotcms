using System;

namespace SYC.SIOT.Client;

public interface ISiotClientLogger
{
	bool IsEnableTrace { get; }

	bool IsEnableInfo { get; }

	bool IsEnableWarn { get; }

	bool IsEnableError { get; }

	void LogTrace(string message, params object[] args);

	void LogInfo(string message, params object[] args);

	void LogWarn(string message, params object[] args);

	void LogWarn(Exception exception, string message, params object[] args);

	void LogError(string message, params object[] args);

	void LogError(Exception exception, string message, params object[] args);
}
