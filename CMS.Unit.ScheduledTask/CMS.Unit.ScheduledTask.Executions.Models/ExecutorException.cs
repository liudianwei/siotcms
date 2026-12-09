using System;

namespace CMS.Unit.ScheduledTask.Executions.Models;

internal class ExecutorException : Exception
{
	public ExecutorException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}
}
