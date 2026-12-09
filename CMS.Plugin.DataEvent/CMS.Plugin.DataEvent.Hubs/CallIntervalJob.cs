using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Quartz;

namespace CMS.Plugin.DataEvent.Hubs;

internal class CallIntervalJob : IJob
{
	public class CallIntervalResponse
	{
		public string FireTime { get; set; }
	}

	public static readonly string RequestKey = "request";

	private readonly IHubContext<DataEventHub> hub;

	public CallIntervalJob(IHubContext<DataEventHub> hub)
	{
		this.hub = hub;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		CallInterval req = (CallInterval)context.MergedJobDataMap[RequestKey];
		await hub.Clients.Client(req.ConnectionId).SendAsync(req.CallbackId, new CallIntervalResponse
		{
			FireTime = context.FireTimeUtc.ToLocalTime().DateTime.ToString("yyyy-MM-dd HH:mm:ss")
		});
		if (!context.NextFireTimeUtc.HasValue)
		{
			await CallIntervalDispatcher.Instance.Slim.WaitAsync();
			try
			{
				CallIntervalDispatcher.Instance.Remove(req);
				await req.StopAsync();
			}
			finally
			{
				CallIntervalDispatcher.Instance.Slim.Release();
			}
		}
	}
}
