using System.Threading.Tasks;
using Ao.ObjectDesign.Message;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Models;

namespace CMS.Unit.DataEvent;

public class DataEventBody : DefaultDataEventBody<EventIdentity, DataPipeline, DataMessage, DataEventRequest>
{
	public DataEventBody(DataEventRequest request, DataPipeline eventPipline)
		: base(request, eventPipline)
	{
	}

	protected override Task<bool> OnStartAsync()
	{
		EventPipline.Start();
		return Task.FromResult(result: true);
	}

	protected override Task<bool> OnStopAsync()
	{
		EventPipline.Stop();
		return Task.FromResult(result: true);
	}

	protected override void OnDisposed()
	{
		EventPipline.Stop();
	}
}
