using CMS.Framework.Models.Hub;

namespace CMS.Plugin.Scripts.Hubs;

public class ScriptConnectionDispatcher : ConnectionDispatcher<ScriptCallbackInfo>
{
	public static ScriptConnectionDispatcher Instance { get; } = new ScriptConnectionDispatcher();

	public object SyncRoot { get; } = new object();
}
