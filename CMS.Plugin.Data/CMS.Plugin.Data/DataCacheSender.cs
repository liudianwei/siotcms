using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Data.Hubs;
using CMS.Unit.Data.Core.Services.Cache;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Data;

internal class DataCacheSender : IDisposable
{
	internal class SendRequest : IEquatable<SendRequest>
	{
		private readonly int hashCode;

		public readonly string? ConnectionId;

		public readonly string? CallbackId;

		public readonly string CacheInstanceId;

		public readonly NotifyType NotifyType;

		public SendRequest(string? connectionId, string? callbackId, string cacheInstanceId, NotifyType notifyType)
		{
			ConnectionId = connectionId;
			CallbackId = callbackId;
			CacheInstanceId = cacheInstanceId;
			NotifyType = notifyType;
			hashCode = HashCode.Combine(connectionId, callbackId, cacheInstanceId, notifyType);
		}

		public override int GetHashCode()
		{
			return hashCode;
		}

		public override bool Equals(object? obj)
		{
			return Equals(obj as SendRequest);
		}

		public bool Equals(SendRequest? other)
		{
			if (other == null)
			{
				return false;
			}
			if (ConnectionId == other.ConnectionId && CallbackId == other.CallbackId && CacheInstanceId == other.CacheInstanceId)
			{
				return NotifyType == other.NotifyType;
			}
			return false;
		}
	}

	public static readonly DataCacheSender Instance = new DataCacheSender();

	private Dictionary<SendRequest, List<DataPlugin.SendBox>> requests = new Dictionary<SendRequest, List<DataPlugin.SendBox>>();

	private readonly SemaphoreSlim locker = new SemaphoreSlim(1);

	private Task? task;

	private bool stop;

	private TimeSpan delayTime;

	public void Push(string connectionId, string callbackId, DataPlugin.SendBox box)
	{
		locker.Wait();
		try
		{
			SendRequest key = new SendRequest(connectionId, callbackId, box.CacheInstanceID, box.NotifyType);
			if (!requests.TryGetValue(key, out List<DataPlugin.SendBox> value))
			{
				value = new List<DataPlugin.SendBox>();
				requests[key] = value;
			}
			value.Add(box);
		}
		finally
		{
			locker.Release();
		}
	}

	public void Start(IServiceScopeFactory factory, TimeSpan delayTime)
	{
		this.delayTime = delayTime;
		task = Task.Factory.StartNew((Func<object?, Task>)Handle, (object?)factory).Unwrap();
		stop = false;
	}

	private async Task Handle(object? state)
	{
		Task t = task;
		TimeSpan delayTime = this.delayTime;
		IServiceScopeFactory factory = (IServiceScopeFactory)state;
		while (!stop && t == task)
		{
			try
			{
				Dictionary<SendRequest, List<DataPlugin.SendBox>> reqs = null;
				await locker.WaitAsync();
				try
				{
					if (requests.Count != 0)
					{
						reqs = requests;
						requests = new Dictionary<SendRequest, List<DataPlugin.SendBox>>();
					}
				}
				finally
				{
					locker.Release();
				}
				if (reqs != null)
				{
					await MergeAsync(factory, reqs);
				}
			}
			catch (Exception ex)
			{
				using IServiceScope serviceScope = factory.CreateScope();
				serviceScope.ServiceProvider.GetRequiredService<ILogger<DataCacheSender>>().LogError(ex.ToString());
			}
			await Task.Delay(delayTime);
		}
	}

	private async Task MergeAsync(IServiceScopeFactory factory, Dictionary<SendRequest, List<DataPlugin.SendBox>> requests)
	{
		using IServiceScope scope = factory.CreateScope();
		IHubContext<DataCacheHub> context = scope.ServiceProvider.GetRequiredService<IHubContext<DataCacheHub>>();
		foreach (KeyValuePair<SendRequest, List<DataPlugin.SendBox>> request in requests)
		{
			DataPlugin.SendBox arg = MergeBoxs(request.Value);
			await context.Clients.Client(request.Key.ConnectionId).SendAsync(request.Key.CallbackId, arg);
		}
	}

	private DataPlugin.SendBox MergeBoxs(List<DataPlugin.SendBox> boxs)
	{
		DataPlugin.SendBox sendBox = new DataPlugin.SendBox
		{
			["cacheInstanceID"] = boxs[0]["cacheInstanceID"],
			["notifyType"] = boxs[0]["notifyType"]
		};
		foreach (KeyValuePair<string, object> item in boxs.SelectMany((DataPlugin.SendBox x) => x))
		{
			if (!(item.Value is DataPlugin.ChartData chartData))
			{
				continue;
			}
			DataPlugin.ChartData chartData2;
			if (sendBox.TryGetValue(item.Key, out object value))
			{
				chartData2 = value as DataPlugin.ChartData;
				if (chartData2 != null)
				{
					goto IL_00c1;
				}
			}
			chartData2 = new DataPlugin.ChartData
			{
				Data = new List<Dictionary<string, object>>()
			};
			sendBox[item.Key] = chartData2;
			goto IL_00c1;
			IL_00c1:
			chartData2.Data.AddRange(chartData.Data);
		}
		return sendBox;
	}

	public void Dispose()
	{
		locker.Dispose();
		GC.SuppressFinalize(this);
	}
}
