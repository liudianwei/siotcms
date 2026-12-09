using System;
using System.Collections.Generic;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Connection.Models.Dtos.Apis.Executions;

/// <summary>
/// 调用API的响应结果
/// </summary>
public class ClientModeAPIHandleResult
{
	/// <summary>
	/// 是否成功
	/// </summary>
	public bool IsSuccess { get; set; }

	/// <summary>
	/// 错误消息
	/// </summary>
	public string ErrorMessage { get; set; }

	public Guid ServiceId { get; set; }

	public string ServiceName { get; set; }

	public Guid InterfaceId { get; set; }

	public string InterfaceName { get; set; }

	/// <summary>
	/// 请求发起时间
	/// </summary>
	public DateTime RequestTime { get; set; }

	/// <summary>
	/// 请求方法
	/// </summary>
	public string Method { get; set; }

	/// <summary>
	/// 请求完整的URL
	/// </summary>
	public string Url { get; set; }

	/// <summary>
	/// 请求Headers
	/// </summary>
	public IDictionary<string, object> RequestHeaders { get; set; }

	/// <summary>
	/// 请求ContentType
	/// </summary>
	public string? RequestContentType { get; set; }

	/// <summary>
	/// 请求Body
	/// </summary>
	public string RequestBody { get; set; }

	/// <summary>
	/// 响应时间，当某些异常情况下，记录捕获异常的时间
	/// </summary>
	public DateTime ResponseTime { get; set; }

	/// <summary>
	/// 耗时(ms)
	/// </summary>
	public double ElapsedTime => (ResponseTime - RequestTime).TotalMilliseconds;

	/// <summary>
	/// 是否发生了网络错误
	/// 当发生网络错误时，不记录响应信息
	/// </summary>
	public bool NetworkError { get; set; }

	/// <summary>
	/// 响应状态码
	/// </summary>
	public int StatusCode { get; set; }

	/// <summary>
	/// 响应Headers
	/// </summary>
	public IDictionary<string, object> ResponseHeaders { get; set; }

	/// <summary>
	/// 响应ContentType
	/// </summary>
	public string ResponseContentType { get; set; }

	/// <summary>
	/// 响应Body
	/// </summary>
	public string ResponseBody { get; set; }

	/// <summary>
	/// 响应字节长度
	/// </summary>
	public int ResponseBytesLength { get; set; }

	/// <summary>
	/// 根据响应定义解析并已写入的变量
	/// </summary>
	public IDictionary<string, object?> WrittenVariables { get; set; }

	/// <summary>
	/// 写变量的结果.
	/// </summary>
	public ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>? WriteResult { get; set; }

	public ClientModeAPIHandleResult()
	{
	}

	public ClientModeAPIHandleResult(bool isSuccess, string errorMsg = "")
	{
		IsSuccess = isSuccess;
		ErrorMessage = errorMsg;
	}
}
