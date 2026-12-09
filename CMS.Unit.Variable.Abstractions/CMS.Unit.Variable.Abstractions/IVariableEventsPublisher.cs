using System;

namespace CMS.Unit.Variable.Abstractions;

public interface IVariableEventsPublisher : IVariableServiceEvents
{
	void RaiseVariableServiceStarted(IServiceProvider serviceProvider);

	void RaiseVariableServiceStoped(IServiceProvider serviceProvider);
}
