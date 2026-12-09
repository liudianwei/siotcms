using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.ObjectDesign.Message;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Models;

namespace CMS.Unit.DataEvent;

public class DataEventManager : DefaultDataEventManager<EventIdentity, DataPipeline, DataMessage, DataEventRequest>
{
	public override async Task<IDataEventBody<EventIdentity, DataPipeline, DataMessage, DataEventRequest>> CreateAsync(DataEventRequest request)
	{
		DataEventBody dataEventBody = new DataEventBody(request, await request.CreatePipelineAsync());
		bodys.TryAdd(request.Id, dataEventBody);
		return dataEventBody;
	}

	public Task RemoveUserAsync(string user)
	{
		List<EventIdentity> ids = bodys.Keys.Where((EventIdentity x) => x.User == user).ToList();
		return StopAsync(ids);
	}
}
