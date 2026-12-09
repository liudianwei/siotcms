using System.Threading.Tasks;
using Castle.DynamicProxy;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CMS.Framework.AOP.Interceptors;

public class LogInfoInterceptor : AsyncInterceptorBase
{
	private ILogger<LogInfoInterceptor> _logger;

	public LogInfoInterceptor(ILogger<LogInfoInterceptor> logger)
	{
		_logger = logger;
	}

	protected override void BeforeProceed(IInvocation invocation)
	{
		string value = JsonConvert.SerializeObject(invocation.Arguments);
		_logger.LogInformation($"Before calling service method {invocation.TargetType.FullName}.{invocation.Method.Name} Arguments:{value}");
	}

	protected override Task AfterProceedAsync(IInvocation invocation, bool hasAsynResult)
	{
		if (hasAsynResult)
		{
			string value = JsonConvert.SerializeObject(ProceedAsyncResult);
			_logger.LogInformation($"After calling service method {invocation.TargetType.FullName}.{invocation.Method.Name} ReturnValue:{value}");
		}
		return Task.CompletedTask;
	}

	protected override void AfterProceedSync(IInvocation invocation)
	{
		_logger.LogInformation("After calling service method " + invocation.TargetType.FullName);
	}
}
