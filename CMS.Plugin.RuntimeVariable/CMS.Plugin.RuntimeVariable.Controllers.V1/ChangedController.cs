using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Adapters;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable.Controllers.V1;

/// <summary>
/// 变量控制器
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/variable")]
public class ChangedController : ControllerBase
{
	[HttpPost("changed")]
	public async Task<IActionResult> ReceivedData([FromServices] IVariableTypeDeterminer determiner, [FromServices] ILogger<ChangedController> logger, [FromServices] SIOTBenchmarkLogger benchmarkLogger)
	{
		Dictionary<string, object?> feature = new Dictionary<string, object>();
		if (Request.Headers.TryGetValue("traceId", out var value))
		{
			feature["traceId"] = value.ToString();
		}
		if (Request.Headers.TryGetValue("traceId", out var traceId) && traceId.Count != 0 && SIOTTraceHelper.traceLru.ContainsKey(traceId))
		{
			object[] args = (string?[]?)traceId;
			logger.LogInformation("Skip siot traceId {traceId}", args);
			return Ok();
		}
		DateTime now = DateTime.Now;
		IVariableDataCache cache = determiner.Cache;
		if (HttpContext.RequestAborted.IsCancellationRequested)
		{
			return Ok();
		}
		string text;
		try
		{
			text = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
		}
		catch (BadHttpRequestException)
		{
			return Ok();
		}
		SiotReceivedEntity data = JsonSerializer.Deserialize<SiotReceivedEntity>(text);
		if (logger.IsEnabled(LogLevel.Information))
		{
			logger.LogInformation($"{now:yyyy-MM-dd HH:mm:ss.fff}\n" + text + "\n" + string.Join("\n", feature.Select((KeyValuePair<string, object> x) => $"{x.Key}={x.Value}")));
		}
		if (data != null && data.Body.TagDatas.Count != 0)
		{
			SiotVariableAdapter siotAdapter = (SiotVariableAdapter)determiner.GetAdapterByName("siot");
			SystemVariableAdapter systemAdapter = (SystemVariableAdapter)determiner.GetAdapterByName("system");
			Dictionary<string, IVariableValue> writes = new Dictionary<string, IVariableValue>();
			DateTime timestamp = DateTime.ParseExact(data.Body.TimestampUTC, "yyyyMMddTHHmmssfffZ", null);
			if (logger.IsEnabled(LogLevel.Information) && benchmarkLogger.IsStarted)
			{
				try
				{
					await benchmarkLogger.WriteChannel.WriteAsync(new SIOTBenchmarkItem(timestamp, data.Body.TagDatas));
				}
				catch (Exception ex2)
				{
					logger.LogError(ex2.ToString());
				}
			}
			foreach (KeyValuePair<string, SiotTagValue> tagData in data.Body.TagDatas)
			{
				try
				{
					bool flag = false;
					VariableInfo variableInfo = null;
					if (variableInfo == null && siotAdapter != null)
					{
						variableInfo = siotAdapter.GetTag(tagData.Key);
					}
					if (variableInfo == null && systemAdapter != null)
					{
						variableInfo = systemAdapter.GetTag(tagData.Key);
					}
					if (variableInfo == null)
					{
						continue;
					}
					if (variableInfo.Type == VariableType.IO)
					{
						IOVariableConfig iOVariableConfig = siotAdapter?.DangerousGetVariableConfig(variableInfo.Name);
						if (siotAdapter != null && iOVariableConfig != null && iOVariableConfig.ReadWriteMode == ReadWriteMode.Write)
						{
							flag = true;
						}
					}
					VariableValue variableValue = new VariableValue
					{
						Value = (flag ? null : tagData.Value.Data),
						DataQuality = (DataQuality)tagData.Value.Quality,
						UpdateTime = timestamp,
						Tag = variableInfo
					};
					try
					{
						variableValue.SetClrValue(variableInfo);
					}
					catch (Exception exception)
					{
						variableValue.Value = null;
						variableValue.DataQuality = DataQuality.NotFormat;
						logger.LogWarning(exception, $"Receive tag<{tagData.Key}> changed value<{tagData.Value.Data}> error");
					}
					writes[tagData.Key] = variableValue;
				}
				catch (Exception ex3)
				{
					logger.LogError(ex3, ex3.Message);
				}
			}
			cache.WriteAndNotify(writes, siotAdapter, now, feature);
			SiotCollectState.Set();
		}
		string text2 = traceId.ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			SIOTTraceHelper.traceLru.AddOrUpdate(text2);
		}
		return Ok();
	}
}
