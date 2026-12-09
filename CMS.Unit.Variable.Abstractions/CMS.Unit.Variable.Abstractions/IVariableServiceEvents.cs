using System;

namespace CMS.Unit.Variable.Abstractions;

public interface IVariableServiceEvents
{
	event Action<IServiceProvider>? OnVariableServiceStarted;

	event Action<IServiceProvider>? OnVariableServiceStoped;
}
