using System.Threading;

namespace CMS.Framework.Models.Hub;

public class DefaultConnectionDispatcher<TCallbackInfo> : ConnectionDispatcher<TCallbackInfo> where TCallbackInfo : CallbackInfo
{
	public static DefaultConnectionDispatcher<TCallbackInfo> Instance { get; } = new DefaultConnectionDispatcher<TCallbackInfo>();

	public SemaphoreSlim SyncRoot { get; } = new SemaphoreSlim(1, 1);
}
