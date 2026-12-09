using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableChannelListener
{
	Task RunAsync(TagChangedEventArgs args, CancellationToken token);
}
