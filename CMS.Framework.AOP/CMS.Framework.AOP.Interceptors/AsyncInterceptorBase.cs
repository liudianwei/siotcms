using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Castle.DynamicProxy;

namespace CMS.Framework.AOP.Interceptors;

public abstract class AsyncInterceptorBase : IInterceptor
{
	protected object? ProceedAsyncResult { get; set; }

	public AsyncInterceptorBase()
	{
	}

	public void Intercept(IInvocation invocation)
	{
		BeforeProceed(invocation);
		try
		{
			invocation.Proceed();
			if (IsAsyncMethod(invocation.MethodInvocationTarget))
			{
				invocation.ReturnValue = (object)InterceptAsync((dynamic)invocation.ReturnValue, invocation);
			}
			else
			{
				AfterProceedSync(invocation);
			}
		}
		catch (Exception ex)
		{
			ProceedErrorSync(invocation, ex);
			throw;
		}
	}

	private bool CheckMethodReturnTypeIsTaskType(MethodInfo method)
	{
		Type returnType = method.ReturnType;
		if (returnType.IsGenericType)
		{
			if (returnType.GetGenericTypeDefinition() == typeof(Task<>) || returnType.GetGenericTypeDefinition() == typeof(ValueTask<>))
			{
				return true;
			}
		}
		else if (returnType == typeof(Task) || returnType == typeof(ValueTask))
		{
			return true;
		}
		return false;
	}

	private bool IsAsyncMethod(MethodInfo method)
	{
		bool flag = Attribute.IsDefined(method, typeof(AsyncStateMachineAttribute), inherit: false);
		bool flag2 = CheckMethodReturnTypeIsTaskType(method);
		return flag & flag2;
	}

	private async Task InterceptAsync(Task task, IInvocation invocation)
	{
		try
		{
			await task.ConfigureAwait(continueOnCapturedContext: false);
			await AfterProceedAsync(invocation, hasAsynResult: false);
		}
		catch (Exception ex)
		{
			await ProceedErrorAsync(invocation, ex);
			throw;
		}
	}

	private async Task<TResult?> InterceptAsync<TResult>(Task<TResult> task, IInvocation invocation)
	{
		try
		{
			ProceedAsyncResult = await task.ConfigureAwait(continueOnCapturedContext: false);
			await AfterProceedAsync(invocation, hasAsynResult: true);
			return (TResult)ProceedAsyncResult;
		}
		catch (Exception ex)
		{
			await ProceedErrorAsync(invocation, ex);
			throw;
		}
	}

	private async ValueTask InterceptAsync(ValueTask task, IInvocation invocation)
	{
		try
		{
			await task.ConfigureAwait(continueOnCapturedContext: false);
			await AfterProceedAsync(invocation, hasAsynResult: false);
		}
		catch (Exception ex)
		{
			await ProceedErrorAsync(invocation, ex);
			throw;
		}
	}

	private async ValueTask<TResult?> InterceptAsync<TResult>(ValueTask<TResult> task, IInvocation invocation)
	{
		ProceedAsyncResult = await task.ConfigureAwait(continueOnCapturedContext: false);
		await AfterProceedAsync(invocation, hasAsynResult: true);
		return (TResult)ProceedAsyncResult;
	}

	protected virtual void BeforeProceed(IInvocation invocation)
	{
	}

	protected virtual void ProceedErrorSync(IInvocation invocation, Exception ex)
	{
	}

	protected virtual Task ProceedErrorAsync(IInvocation invocation, Exception ex)
	{
		return Task.CompletedTask;
	}

	protected virtual void AfterProceedSync(IInvocation invocation)
	{
	}

	protected virtual Task AfterProceedAsync(IInvocation invocation, bool hasAsynResult)
	{
		return Task.CompletedTask;
	}
}
