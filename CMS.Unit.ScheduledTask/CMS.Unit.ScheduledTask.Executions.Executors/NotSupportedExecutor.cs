using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Executions.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class NotSupportedExecutor : ActionExecutorBase
{
	private readonly ILogger<NotSupportedExecutor> _logger;

	public NotSupportedExecutor(ILogger<NotSupportedExecutor> logger)
	{
		_logger = logger;
	}

	protected override Task ExecuteInternalAsync(Node node)
	{
		_logger.LogWarning("The method {Method} of CallBlock {Id} is not supported.", node.Method, node.Id);
		return Task.CompletedTask;
	}
}
