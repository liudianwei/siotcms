using System.Threading;
using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class CallIntervalDispatcher : ConnectionDispatcher<CallInterval>
{
	public static CallIntervalDispatcher Instance { get; } = new CallIntervalDispatcher();

	public SemaphoreSlim Slim { get; } = new SemaphoreSlim(1, 1);

	public object SyncRoot { get; } = new object();
}
