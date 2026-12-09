using System;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class DelegateVariableChannelListener : IVariableChannelListener
{
	public Func<TagChangedEventArgs, CancellationToken, Task> RunFunc { get; }

	public DelegateVariableChannelListener(Func<TagChangedEventArgs, CancellationToken, Task> runFunc)
	{
		RunFunc = runFunc;
	}

	public Task RunAsync(TagChangedEventArgs args, CancellationToken token)
	{
		return RunFunc(args, token);
	}
}
