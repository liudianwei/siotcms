using System;
using System.Threading.Tasks;
using CMS.Framework.Attributes;
using CMS.Framework.UnitOfWork;
using Castle.DynamicProxy;

namespace CMS.Framework.AOP.Interceptors;

public class TransactionInterceptor<T> : AsyncInterceptorBase where T : IUnitOfWork
{
	private readonly IUnitOfWork _uow;

	public TransactionInterceptor(T uow)
	{
		_uow = uow;
	}

	protected override void BeforeProceed(IInvocation invocation)
	{
		object[] customAttributes = invocation.MethodInvocationTarget.GetCustomAttributes(inherit: true);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (customAttributes[i] is TransactionalAttribute)
			{
				_uow.Begin();
				break;
			}
		}
	}

	protected override async Task AfterProceedAsync(IInvocation invocation, bool hasAsynResult)
	{
		object[] customAttributes = invocation.MethodInvocationTarget.GetCustomAttributes(inherit: false);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (!(customAttributes[i] is TransactionalAttribute))
			{
				continue;
			}
			try
			{
				await _uow.CommitAsync();
			}
			catch (Exception)
			{
				try
				{
					await _uow.RollBackAsync();
				}
				catch (Exception)
				{
				}
				throw;
			}
			break;
		}
	}

	protected override void AfterProceedSync(IInvocation invocation)
	{
		object[] customAttributes = invocation.MethodInvocationTarget.GetCustomAttributes(inherit: false);
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (!(customAttributes[i] is TransactionalAttribute))
			{
				continue;
			}
			try
			{
				_uow.Commit();
			}
			catch (Exception)
			{
				try
				{
					_uow.RollBack();
				}
				catch (Exception)
				{
				}
				throw;
			}
		}
	}

	protected override void ProceedErrorSync(IInvocation invocation, Exception ex)
	{
		try
		{
			_uow.RollBack();
		}
		catch (Exception)
		{
		}
		throw ex;
	}

	protected override async Task ProceedErrorAsync(IInvocation invocation, Exception ex)
	{
		try
		{
			await _uow.RollBackAsync();
		}
		catch (Exception)
		{
		}
		throw ex;
	}
}
