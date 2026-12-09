using System;

namespace CMS.Unit.Variable.Abstractions;

public class VariableEventsPublisher : IVariableEventsPublisher, IVariableServiceEvents
{
	public event Action<IServiceProvider>? OnVariableServiceStarted;

	public event Action<IServiceProvider>? OnVariableServiceStoped;

	public void RaiseVariableServiceStarted(IServiceProvider serviceProvider)
	{
		if (OnVariableServiceStarted != null)
		{
			OnVariableServiceStarted(serviceProvider);
		}
	}

	public void RaiseVariableServiceStoped(IServiceProvider serviceProvider)
	{
		if (OnVariableServiceStoped != null)
		{
			OnVariableServiceStoped(serviceProvider);
		}
	}
}
