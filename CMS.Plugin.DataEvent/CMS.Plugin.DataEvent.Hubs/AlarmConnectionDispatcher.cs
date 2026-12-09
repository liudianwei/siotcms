using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class AlarmConnectionDispatcher : ConnectionDispatcher<AlarmCallbackInfo>
{
	public static AlarmConnectionDispatcher Instance { get; } = new AlarmConnectionDispatcher();

	public object SyncRoot { get; } = new object();
}
