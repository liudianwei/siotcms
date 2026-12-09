using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CMS.DataPersistence.Data;
using CMS.Framework.DataPipline;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Consts.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.Executions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using SqlKata;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.Unit.Connection.Services.Apis;

public class ApiInvokedLogQueryService : IApiInvokedLogQueryService
{
	private readonly ILogger<ApiInvokedLogQueryService> _logger;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	private QueryFactory _queryFactory;

	public ApiInvokedLogQueryService(IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor, ILogger<ApiInvokedLogQueryService> logger)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
		_projectAccessor = projectAccessor ?? throw new ArgumentNullException("projectAccessor");
		Init();
	}

	public async Task<List<ClientModeAPIHandleResult>> QueryAsync(string? method, bool? isSuccess, DateTime? beginTime, DateTime? endTime, string? keyword)
	{
		Query query = _queryFactory.Query(InterconnectionConst.InterconnectionAPICallLogTableID.ToString());
		query = query.OrderByDesc("请求时间");
		if (!string.IsNullOrEmpty(method))
		{
			query = query.Where("请求方法", method);
		}
		if (isSuccess == true)
		{
			query = query.Where((Query q) => q.WhereStarts("响应状态码", "2").OrWhereStarts("响应状态码", "3"));
		}
		else if (isSuccess == false)
		{
			query = query.WhereRaw("NOT (响应状态码 LIKE '2%' OR 响应状态码 LIKE '3%')");
		}
		if (beginTime.HasValue)
		{
			query = query.Where("请求时间", ">=", beginTime.Value);
		}
		if (endTime.HasValue)
		{
			query = query.Where("请求时间", "<=", endTime.Value);
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			query = query.Where((Query q) => q.WhereLike("服务名称", "%" + keyword + "%").OrWhereLike("接口名称", "%" + keyword + "%").OrWhereLike("错误消息", "%" + keyword + "%")
				.OrWhereLike("请求方法", "%" + keyword + "%")
				.OrWhereLike("请求地址", "%" + keyword + "%")
				.OrWhereLike("请求Headers", "%" + keyword + "%")
				.OrWhereLike("请求ContentType", "%" + keyword + "%")
				.OrWhereLike("请求Body", "%" + keyword + "%")
				.OrWhereLike("响应状态码", "%" + keyword + "%")
				.OrWhereLike("响应Headers", "%" + keyword + "%")
				.OrWhereLike("响应ContentType", "%" + keyword + "%")
				.OrWhereLike("响应Body", "%" + keyword + "%"));
		}
		return (from p in (await (ConfiguredTaskAwaitable<IEnumerable<object>>)query.GetAsync().ConfigureAwait(continueOnCapturedContext: false)).Select((Func<object, IDictionary<string, object>>)((dynamic p) => new RouteValueDictionary(p))).ToList()
			select Cast(p)).ToList();
	}

	private void Init()
	{
		IDataSourceProvider? currentProvider = _dataRuntimeConfig.GetCurrentProvider();
		string text = _projectAccessor.GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult()
			.Info.Id.ToLower() + "_data";
		_logger.LogInformation("Init database=" + text);
		Compiler compiler = currentProvider.Get<Compiler, int>(0);
		DbConnection dbConnection = _dataRuntimeConfig.GetDbConnection(text);
		_queryFactory = new QueryFactory(dbConnection, compiler);
	}

	private ClientModeAPIHandleResult Cast(IDictionary<string, object> input)
	{
		return new ClientModeAPIHandleResult
		{
			ServiceId = TakeValue<Guid>(input, "服务ID"),
			ServiceName = TakeValue<string>(input, "服务名称"),
			InterfaceId = TakeValue<Guid>(input, "接口ID"),
			InterfaceName = TakeValue<string>(input, "接口名称"),
			ErrorMessage = TakeValue<string>(input, "错误消息"),
			RequestTime = TakeValue<DateTime>(input, "请求时间"),
			Method = TakeValue<string>(input, "请求方法"),
			Url = TakeValue<string>(input, "请求地址"),
			RequestHeaders = TakeValue<Dictionary<string, object>>(input, "请求Headers"),
			RequestContentType = TakeValue<string>(input, "请求ContentType"),
			RequestBody = ReveresEscapeString(TakeValue<string>(input, "请求Body")),
			ResponseTime = TakeValue<DateTime>(input, "响应时间"),
			NetworkError = (TakeValue<string>(input, "是否网络错误") == "是"),
			StatusCode = TakeValue<int>(input, "响应状态码"),
			ResponseHeaders = TakeValue<Dictionary<string, object>>(input, "响应Headers"),
			ResponseContentType = TakeValue<string>(input, "响应ContentType"),
			ResponseBody = ReveresEscapeString(TakeValue<string>(input, "响应Body"))
		};
	}

	private T TakeValue<T>(IDictionary<string, object> input, string dataKey)
	{
		object obj = null;
		try
		{
			if (!input.ContainsKey(dataKey) || input[dataKey] == null)
			{
				obj = default(T);
			}
			else if (typeof(T) == typeof(Guid))
			{
				obj = Guid.Parse(input[dataKey].ToString());
			}
			else if (typeof(T) == typeof(string))
			{
				obj = input[dataKey].ToString();
			}
			else if (typeof(T) == typeof(bool))
			{
				obj = bool.Parse(input[dataKey].ToString());
			}
			else if (typeof(T) == typeof(DateTime))
			{
				obj = DateTime.Parse(input[dataKey].ToString());
			}
			else if (typeof(T) == typeof(Dictionary<string, object>))
			{
				obj = ReveresEscapeString(input[dataKey].ToString()).FromJsonString<IDictionary<string, object>>();
			}
			else if (typeof(T) == typeof(Dictionary<string, object>))
			{
				obj = ReveresEscapeString(input[dataKey].ToString()).FromJsonString<IDictionary<string, object>>();
			}
			else if (typeof(T) == typeof(double))
			{
				obj = double.Parse(input[dataKey].ToString());
			}
			else if (typeof(T) == typeof(int))
			{
				obj = (int)double.Parse(input[dataKey].ToString());
			}
		}
		catch (Exception exception)
		{
			obj = default(T);
			_logger.LogError(exception, $"TakeValue Error input:{input.ToJsonString()} dataKey:{dataKey} ");
		}
		return (T)obj;
	}

	public string ReveresEscapeString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return value.Replace("\\\\", "\\").Replace("''", "'");
	}
}
