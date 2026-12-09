using System.Threading;
using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class AlarmsConnectionDispatcher : ConnectionDispatcher<AlarmsCallbackInfo>
{
	public static AlarmsConnectionDispatcher Instance { get; } = new AlarmsConnectionDispatcher();

	public SemaphoreSlim SyncRoot { get; } = new SemaphoreSlim(1, 1);
}
