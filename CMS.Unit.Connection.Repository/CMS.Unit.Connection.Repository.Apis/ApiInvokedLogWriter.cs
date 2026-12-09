using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;
using CMS.Unit.Connection.Repository.Abstractions.Apis;
using Microsoft.Extensions.DependencyInjection;
using SYC.Threading;

namespace CMS.Unit.Connection.Repository.Apis;

public class ApiInvokedLogWriter : IApiInvokedLogWriter
{
	private const int MaxTextLength = 16383;

	private readonly BackgroundThreadHelper _flushThread;

	private List<Dictionary<string, object>> _insertRqeuest = new List<Dictionary<string, object>>();

	private readonly IServiceScopeFactory _serviceScopeFactory;

	public ApiInvokedLogWriter(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException("serviceScopeFactory");
		_flushThread = new BackgroundThreadHelper(TimeSpan.FromSeconds(3.0), FlushThreadFunc);
		_flushThread.Start();
	}

	public void Insert(ClientModeAPIHandleResult item)
	{
		lock (_insertRqeuest)
		{
			_insertRqeuest.Add(Cast(item));
		}
	}

	private void FlushThreadFunc()
	{
		List<Dictionary<string, object>> list;
		lock (_insertRqeuest)
		{
			list = _insertRqeuest.ToList();
			_insertRqeuest.Clear();
		}
		if (!list.Any())
		{
			return;
		}
		Cast(list, out List<string> cols, out List<object[]> data);
		using IServiceScope serviceScope = _serviceScopeFactory.CreateScope();
		serviceScope.ServiceProvider.GetRequiredService<IApiInvokedLogRepository>().Insert(cols, data);
	}

	private string EscapeString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		string text = value.Replace("\\", "\\\\").Replace("'", "''");
		if (text.Length > 16383)
		{
			text = text.Substring(0, 16383);
		}
		return text;
	}

	private Dictionary<string, object> Cast(ClientModeAPIHandleResult item)
	{
		return new Dictionary<string, object>
		{
			{
				"记录时间",
				DateTime.Now
			},
			{ "服务ID", item.ServiceId },
			{ "服务名称", item.ServiceName },
			{ "接口ID", item.InterfaceId },
			{ "接口名称", item.InterfaceName },
			{ "错误消息", item.ErrorMessage },
			{ "请求时间", item.RequestTime },
			{ "请求方法", item.Method },
			{ "请求地址", item.Url },
			{
				"请求Headers",
				EscapeString(item.RequestHeaders.ToJsonString())
			},
			{ "请求ContentType", item.RequestContentType },
			{
				"请求Body",
				EscapeString(item.RequestBody)
			},
			{ "响应时间", item.ResponseTime },
			{
				"耗时",
				(item.ElapsedTime < 0.0) ? 0.0 : item.ElapsedTime
			},
			{
				"是否网络错误",
				item.NetworkError ? "是" : "否"
			},
			{ "响应状态码", item.StatusCode },
			{
				"响应Headers",
				EscapeString(item.ResponseHeaders.ToJsonString())
			},
			{ "响应ContentType", item.ResponseContentType },
			{
				"响应Body",
				EscapeString(item.ResponseBody)
			}
		};
	}

	private void Cast(List<Dictionary<string, object>> items, out List<string> cols, out List<object[]> data)
	{
		cols = new List<string>();
		data = new List<object[]>();
		for (int i = 0; i < items.Count; i++)
		{
			List<KeyValuePair<string, object>> list = items[i].ToList();
			object[] array = new object[list.Count];
			for (int j = 0; j < list.Count; j++)
			{
				KeyValuePair<string, object> keyValuePair = list[j];
				if (i == 0)
				{
					cols.Add(keyValuePair.Key);
				}
				array[j] = keyValuePair.Value;
			}
			data.Add(array);
		}
	}
}
