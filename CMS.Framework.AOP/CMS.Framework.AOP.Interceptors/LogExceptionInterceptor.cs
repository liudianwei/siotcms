using System;
using System.Threading.Tasks;
using CMS.Framework.Attributes;
using Castle.DynamicProxy;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.AOP.Interceptors;

public class LogExceptionInterceptor : AsyncInterceptorBase
{
	private readonly ILogger<LogExceptionInterceptor> _logger;

	public LogExceptionInterceptor(ILogger<LogExceptionInterceptor> logger)
	{
		_logger = logger;
	}

	protected override void ProceedErrorSync(IInvocation invocation, Exception ex)
	{
		object[] customAttributes = invocation.MethodInvocationTarget.GetCustomAttributes(inherit: false);
		foreach (object obj in customAttributes)
		{
			if (obj is LogExceptionAttribute)
			{
				_logger.LogError(ex, "Calling service method " + invocation.TargetType.FullName + "." + invocation.Method.Name);
				if (!(obj as LogExceptionAttribute).Handle)
				{
					throw ex;
				}
			}
		}
	}

	protected override Task ProceedErrorAsync(IInvocation invocation, Exception ex)
	{
		ProceedErrorSync(invocation, ex);
		return Task.CompletedTask;
	}
}
