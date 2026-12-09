using System.Threading;
using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class ExpressionConnectionDispatcher : ConnectionDispatcher<ExpressionCallbackInfo>
{
	public static ExpressionConnectionDispatcher Instance { get; } = new ExpressionConnectionDispatcher();

	public SemaphoreSlim Slim { get; } = new SemaphoreSlim(1, 1);
}
