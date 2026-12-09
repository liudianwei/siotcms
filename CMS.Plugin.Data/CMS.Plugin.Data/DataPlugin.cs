using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Data.Stressing;
using CMS.Framework.AspNetCore.Models.SignalR;
using CMS.Plugin.Data.Hubs;
using CMS.Project.Abstractions;
using CMS.Unit.Data;
using CMS.Unit.Data.Abstractions;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.Data.Core.Services.Cache;
using CMS.Unit.Data.DataSetProviders;
using CMS.Unit.Data.Services;
using CMS.Unit.DataConfig;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Jobs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using SYC.Plugin;
using Structing.Core;
using Structing.Web;

namespace CMS.Plugin.Data;

[EnableApplicationPart]
public class DataPlugin : PluginEntry
{
	internal class SendBox : Dictionary<string, object>
	{
		public string CacheInstanceID { get; set; }

		public NotifyType NotifyType { get; set; }
	}

	internal class ChartData
	{
		public List<Dictionary<string, object?>> Data { get; set; }
	}

	private IReadyContext? readyContext;

	public override void Register(IRegisteContext context)
	{
		base.Register(context);
		context.Services.AddScoped<IFillingTableConversion, FillingTableConversion>();
		context.Services.AddSingleton<BackupCleanService>();
		context.Services.AddScoped<DataOperatorHelper>();
		context.Services.AddSingleton<ITableColumnsFilter, AlarmTableColumnsFilter>();
		context.Services.AddSingleton<MigrationBlacklists>();
		context.Services.AddDataManagerService();
		context.Services.AddSingleton(DataCahceDispatcher.Instance);
		context.Services.AddScoped<DataProjectWrapperFileUnit>();
		context.Services.AddScoped((Func<IServiceProvider, IProjectPackerFileUnit>)((IServiceProvider service) => service.GetRequiredService<DataProjectWrapperFileUnit>()));
		context.Services.AddScoped((Func<IServiceProvider, IProjectUnpackerFileUnit>)((IServiceProvider service) => service.GetRequiredService<DataProjectWrapperFileUnit>()));
		context.Services.AddScoped((Func<IServiceProvider, IProjectCleanUnit>)((IServiceProvider service) => service.GetRequiredService<DataProjectWrapperFileUnit>()));
		context.Services.AddSingleton(new SignalREntrity(typeof(DataCacheHub), "/hubs/v1/datacache"));
		context.Services.AddScoped<DBHelper>();
		context.Services.AddScoped<IDataService, DataService>();
		context.Services.AddScoped<IDataSetProviderFactory, DataSetProviderFactory>();
		context.Services.AddScoped<IDataSetProvider, DefaultDataSetProvider>();
		context.Services.AddScoped<IDataSetProvider, HistoryDataSetProvider>();
		context.Services.AddScoped<HistoryDataSetProvider>();
		context.Services.AddScoped<IDataSetProvider, RealtimeDataSetProvider>();
		context.Services.AddScoped<HistoryDataSetProviderHelper>();
		context.AddTrace("cms.data", new string[1] { "cms.data" }, new string[1] { "cms.data" });
	}

	public override Task ReadyAsync(IReadyContext context)
	{
		readyContext = context;
		context.GetRequiredService<CacheUnitCacheManager>().OnDataChange += OnMgrOnDataChange;
		DataCacheSender.Instance.Start(context.GetRequiredService<IServiceScopeFactory>(), TimeSpan.FromSeconds(1.0));
		return base.ReadyAsync(context);
	}

	private void OnMgrOnDataChange(object sender, CacheUnitCacheManagerDataChangeEventArgs<KeyValuePair<string, object>[]> args)
	{
		using IServiceScope serviceScope = readyContext.CreateScope();
		serviceScope.ServiceProvider.GetRequiredService<DataCahceDispatcher>();
		serviceScope.ServiceProvider.GetRequiredService<IHubContext<DataCacheHub>>();
		List<DataRoot> list = null;
		lock (DataCahceDispatcher.Instance.SyncRoot)
		{
			list = DataCahceDispatcher.Instance.Where((DataRoot x) => x.TableId == args.CacheInstanceID).ToList();
		}
		foreach (DataRoot item in list)
		{
			SendBox sendBox = new SendBox
			{
				["cacheInstanceID"] = args.CacheInstanceID,
				["notifyType"] = args.NotifyType,
				NotifyType = args.NotifyType,
				CacheInstanceID = args.CacheInstanceID
			};
			ChartData value = new ChartData
			{
				Data = ToMap(args.Data, item.Formatters)
			};
			sendBox[item.Id] = value;
			DataCacheSender.Instance.Push(item.ConnectionId, item.CallbackId, sendBox);
		}
	}

	private List<Dictionary<string, object?>> ToMap(List<KeyValuePair<string, object>[]> datas, DataFormatter[] formatters)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>(datas.Count);
		for (int i = 0; i < datas.Count; i++)
		{
			KeyValuePair<string, object>[] array = datas[i];
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int j = 0; j < array.Length; j++)
			{
				KeyValuePair<string, object> itemVal = array[j];
				object value = itemVal.Value;
				DataFormatter f = formatters.FirstOrDefault((DataFormatter x) => x.FieldName == itemVal.Key);
				string text = null;
				if (!(value is bool))
				{
					text = QueryJsonConverter.AsString(value, (f?.Format).GetValueOrDefault(), (DateTime s) =>
					{
						if (!string.IsNullOrEmpty(f?.TimeFormat))
						{
							return s.ToString(f.TimeFormat);
						}
						return (f?.Info != null) ? f.Info.FormatTime(f.FieldName, s) : s.ToString("yyyy-MM-dd HH:mm:ss");
					});
				}
				else
				{
					text = (((bool)value) ? "1" : "0");
				}
				dictionary[itemVal.Key] = text;
			}
			list.Add(dictionary);
		}
		return list;
	}
}
