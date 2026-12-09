using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.DataConfig.Abstractions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Plugin.Data.Hubs;

public class DataCacheHub : Hub
{
	private readonly IServiceProvider serviceProvider;

	private static readonly JsonSerializerOptions options = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	public DataCacheHub(IServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider;
	}

	public async Task Join(HubGetDataRequest request, string callbackId)
	{
		serviceProvider.GetRequiredService<CacheUnitCacheManager>();
		IFillingTableConversion requiredService = serviceProvider.GetRequiredService<IFillingTableConversion>();
		MigratorTypeInfo m = await requiredService.GetMigratorTypeAsync(request.DataSetId);
		request.ReplaceNames(m, noAgger: false);
		DataFormatter[] formatters = request.Dimensions.Select((DimensionConfig x) => new DataFormatter
		{
			FieldName = x.FieldName,
			TimeFormat = x.TimeFormat,
			Info = m
		}).Concat(request.Measures.Select((SaveDataConfigMeasure x) => new DataFormatter
		{
			FieldName = x.FieldName,
			TimeFormat = x.TimeFormat,
			Format = x.DataFormat,
			Info = m
		})).ToArray();
		DataRoot dataRoot = new DataRoot(Context.ConnectionId, callbackId, request.DataSetId, request.Id, formatters);
		lock (DataCahceDispatcher.Instance.SyncRoot)
		{
			int num = DataCahceDispatcher.Instance.FindIndex((DataRoot x) => x.ConnectionId == Context.ConnectionId && x.CallbackId == callbackId);
			if (num == -1)
			{
				DataCahceDispatcher.Instance.Add(dataRoot);
			}
			else
			{
				DataCahceDispatcher.Instance[num] = dataRoot;
			}
		}
	}

	private void Quit(string callbackId)
	{
		lock (DataCahceDispatcher.Instance.SyncRoot)
		{
			DataCahceDispatcher.Instance.RemoveAll((DataRoot x) => x.ConnectionId == Context.ConnectionId && x.CallbackId == callbackId);
		}
	}

	public override Task OnDisconnectedAsync(Exception? exception)
	{
		lock (DataCahceDispatcher.Instance.SyncRoot)
		{
			DataCahceDispatcher.Instance.RemoveAll((DataRoot x) => x.ConnectionId == Context.ConnectionId);
		}
		return base.OnDisconnectedAsync(exception);
	}

	[HubMethodName("on")]
	public async Task On(OnClientInputs input)
	{
		if (string.Equals("Join", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			HubGetDataRequest request = input.Params.Deserialize<HubGetDataRequest>(options);
			await Join(request, input.CallbackId);
		}
	}

	[HubMethodName("off")]
	public void Off(OffClientInputs input)
	{
		if (string.Equals("Join", input.Type, StringComparison.OrdinalIgnoreCase))
		{
			Quit(input.CallbackId);
		}
	}
}
