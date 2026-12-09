using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// API接口模拟及相关变量配置
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/simulation")]
[ApiVersion("1.0")]
public class SimulationController : ControllerBase
{
	private const string DefaultResponseStatusCodeVar = "ResponseStatusCode";

	private const string DefaultResponseBodyVar = "ResponseBody";

	private const string DefaultResponseContentTypeVar = "ResponseContentType";

	private static string _responseStatusCodeVar = "ResponseStatusCode";

	private static string _responseBodyVar = "ResponseBody";

	private static string _responseContentTypeVar = "ResponseContentType";

	private readonly IVariableDataCache _variableDataCache;

	private readonly ILogger<SimulationController> _logger;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="variableDataCache">变量缓存</param>
	/// <param name="logger">日志记录器</param>
	public SimulationController(IVariableDataCache variableDataCache, ILogger<SimulationController> logger)
	{
		_variableDataCache = variableDataCache;
		_logger = logger;
	}

	/// <summary>
	/// 获得存储ResponseStatusCode的变量名
	/// </summary>
	/// <returns></returns>
	[HttpGet("setting/response-status-code-var")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult GetResponseStatusCodeVarAsync()
	{
		return Ok(_responseBodyVar);
	}

	/// <summary>
	/// 更新存储ResponseStatusCode的变量名
	/// 重启服务后将恢复回默认值
	/// </summary>
	/// <param name="var">变量名</param>
	/// <returns></returns>
	/// <exception cref="T:CMS.Framework.Exceptions.CMSArgumentException"></exception>
	[HttpPut("setting/response-status-code-var/{var}")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult UpdateResponseStatusCodeVar(string var)
	{
		if (string.IsNullOrWhiteSpace(var))
		{
			throw new CMSArgumentException("变量名不能为空。");
		}
		_responseStatusCodeVar = var;
		return Ok(_responseStatusCodeVar);
	}

	/// <summary>
	/// 获得存储ResponseBody的变量名
	/// </summary>
	/// <returns></returns>
	[HttpGet("setting/response-body-var")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult GetResponseBodyVarAsync()
	{
		return Ok(_responseBodyVar);
	}

	/// <summary>
	/// 更新存储ResponseBody的变量名
	/// 重启服务后将恢复回默认值
	/// </summary>
	/// <param name="var">变量名</param>
	/// <returns></returns>
	/// <exception cref="T:CMS.Framework.Exceptions.CMSArgumentException"></exception>
	[HttpPut("setting/response-body-var/{var}")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult UpdateResponseBodyVar(string var)
	{
		if (string.IsNullOrWhiteSpace(var))
		{
			throw new CMSArgumentException("变量名不能为空。");
		}
		_responseBodyVar = var;
		return Ok(_responseBodyVar);
	}

	/// <summary>
	/// 获得存储ResponseContentType的变量名
	/// </summary>
	/// <returns></returns>
	[HttpGet("setting/response-content-type-var")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult GetResponseContentTypeVarAsync()
	{
		return Ok(_responseContentTypeVar);
	}

	/// <summary>
	/// 更新存储ResponseContentType的变量名
	/// 重启服务后将恢复回默认值
	/// </summary>
	/// <param name="var">变量名</param>
	/// <returns></returns>
	/// <exception cref="T:CMS.Framework.Exceptions.CMSArgumentException"></exception>
	[HttpPut("setting/response-content-type-var/{var}")]
	[ProducesResponseType(typeof(string), 200)]
	public IActionResult UpdateResponseContentTypeVar(string var)
	{
		if (string.IsNullOrWhiteSpace(var))
		{
			throw new CMSArgumentException("变量名不能为空。");
		}
		_responseContentTypeVar = var;
		return Ok(_responseContentTypeVar);
	}

	/// <summary>
	/// 模拟GET请求
	/// </summary>
	/// <param name="uri">URI</param>
	[HttpGet("{**uri}")]
	public async Task GetRequest(string uri)
	{
		await LogRequest();
		ResponseContent();
	}

	/// <summary>
	/// 模拟DELETE请求
	/// </summary>
	/// <param name="uri">URI</param>
	[HttpDelete("{**uri}")]
	public async Task DeleteRequest(string uri)
	{
		await LogRequest();
		ResponseContent();
	}

	/// <summary>
	/// 模拟POST请求
	/// </summary>
	/// <param name="uri">URI</param>
	[HttpPost("{**uri}")]
	public async Task PostRequest(string uri)
	{
		await LogRequest();
		ResponseContent();
	}

	/// <summary>
	/// 模拟PUT请求
	/// </summary>
	/// <param name="uri">URI</param>
	[HttpPut("{**uri}")]
	public async Task PutRequest(string uri)
	{
		await LogRequest();
		ResponseContent();
	}

	/// <summary>
	/// 模拟PATCH请求
	/// </summary>
	/// <param name="uri">URI</param>
	[HttpPatch("{**uri}")]
	public async Task PatchRequest(string uri)
	{
		await LogRequest();
		ResponseContent();
	}

	private async Task LogRequest()
	{
		if (!_logger.IsEnabled(LogLevel.Information))
		{
			return;
		}
		_logger.LogInformation("=== Start to Log Request ===");
		_logger.LogInformation("{method} {url}", Request.Method, Request.GetDisplayUrl());
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, StringValues> header in Request.Headers)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(global::System.Environment.NewLine);
			}
			stringBuilder.Append(header.Key).Append(" = ").Append(header.Value.ToString());
		}
		if (stringBuilder.Length > 0)
		{
			_logger.LogInformation(stringBuilder.ToString());
		}
		string text = await GetRequestBody();
		if (!string.IsNullOrEmpty(text))
		{
			_logger.LogInformation("=== Headers above, Body below ===");
			_logger.LogInformation(text);
		}
		_logger.LogInformation("=== Finish to Log Request ===");
	}

	private async Task<string> GetRequestBody()
	{
		StringBuilder sb = new StringBuilder();
		if (Request.Body.CanRead)
		{
			using StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8);
			string value = await reader.ReadToEndAsync();
			if (!string.IsNullOrEmpty(value))
			{
				sb.Append(value);
			}
		}
		if (Request.HasFormContentType && Request.Form.Count > 0)
		{
			string value2 = (Request.ContentType.Contains("urlencoded", StringComparison.OrdinalIgnoreCase) ? "&" : global::System.Environment.NewLine);
			foreach (KeyValuePair<string, StringValues> item in Request.Form)
			{
				foreach (string? item2 in item.Value)
				{
					if (sb.Length > 0)
					{
						sb.Append(value2);
					}
					sb.Append(item.Key).Append('=').Append(item2);
				}
			}
		}
		return sb.ToString();
	}

	private void ResponseContent()
	{
		int num = ReadStatusCode();
		Response.StatusCode = num;
		_logger.LogInformation($"ResponseStatusCode = {num}");
		string text = ReadStringValue(_responseContentTypeVar);
		if (string.IsNullOrWhiteSpace(text))
		{
			_logger.LogInformation("ResponseContentType is not specified, will not return Body.");
			return;
		}
		Response.ContentType = text;
		_logger.LogInformation("ResponseContentType = " + text);
		string text2 = ReadStringValue(_responseBodyVar);
		if (!string.IsNullOrEmpty(text2))
		{
			_logger.LogInformation("ResponseBody = " + global::System.Environment.NewLine + text2);
			byte[] bytes = Encoding.UTF8.GetBytes(text2);
			Response.ContentLength = bytes.Length;
			Response.BodyWriter.Write(bytes);
		}
	}

	private string? ReadStringValue(string var)
	{
		if (_variableDataCache.Raws.TryGetValue(var, out IVariableValue value) && value.Value != null)
		{
			return value.Value.ToString();
		}
		return null;
	}

	private int ReadStatusCode()
	{
		if (_variableDataCache.Raws.TryGetValue(_responseStatusCodeVar, out IVariableValue value) && value.Value != null && int.TryParse(value.Value.ToString(), out var result))
		{
			return result;
		}
		return 200;
	}
}
