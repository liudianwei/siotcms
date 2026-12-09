using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models;
using CMS.Unit.Scripts.Models.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public class ExecuteScriptExecutor : ActionExecutorBase
{
	private class Config
	{
		public string Name { get; set; }
	}

	private static readonly TimeSpan ScriptExecuterReadyTimeout = TimeSpan.FromSeconds(30.0);

	private readonly IScriptsNodeService _nodeService;

	private readonly IScriptsInfoService _infoService;

	private readonly IMediator _mediator;

	private readonly ILogger<ExecuteScriptExecutor> _logger;

	private readonly IScriptExecuterManager _scriptExecuterManager;

	public ExecuteScriptExecutor(IScriptsNodeService nodeService, IScriptsInfoService infoService, IMediator mediator, ILogger<ExecuteScriptExecutor> logger, IScriptExecuterManager scriptExecuterManager)
	{
		_nodeService = nodeService;
		_infoService = infoService;
		_mediator = mediator;
		_logger = logger;
		_scriptExecuterManager = scriptExecuterManager;
	}

	protected override async Task ExecuteInternalAsync(Node node)
	{
		ActionExecutorTrack track = AppendNewTrack("[调用]系统.执行脚本");
		List<CMS.Unit.ScheduledTask.Executions.Models.Argument> list = ExecutorHelper.ValidateArguments(node);
		string name = GetScriptName(list[0]);
		bool wait = GetWait(list);
		track.SetTitle("[调用]系统.执行脚本(\"" + name + "\")").SetOutput(null);
		_logger.LogInformation("开始执行脚本: {ScriptName}, Wait: {Wait}", name, wait);
		ScriptsNode scriptsNode = await _nodeService.FindNodeAsync(name);
		if (scriptsNode == null)
		{
			throw new ArgumentException("Script node " + name + " not found");
		}
		ScriptsFullInfo scriptsFullInfo = await _infoService.FindViewAsync(scriptsNode.Id);
		if (scriptsFullInfo == null)
		{
			throw new ArgumentException("Script content for " + name + " not found");
		}
		string scriptId = $"{name}_{Guid.NewGuid()}";
		ScriptExecutionRequest request = new ScriptExecutionRequest
		{
			Script = scriptsFullInfo.Content,
			Wait = wait,
			Run = true,
			ScriptId = scriptId
		};
		Dictionary<string, object> output = new Dictionary<string, object>();
		try
		{
			if (!_scriptExecuterManager.IsScriptExecuterReady())
			{
				_logger.LogWarning("脚本执行器未就绪，等待脚本执行器连接后重试执行脚本: {ScriptName}", name);
				await WaitForScriptExecuterReadyAsync(ScriptExecuterReadyTimeout);
			}
			ScriptExecutionResponse response = await _mediator.Send(request);
			if (!response.Success)
			{
				_logger.LogError("脚本执行失败: {ScriptName}, 错误: {Error}", name, response.ErrorMessage);
				throw new InvalidOperationException("Script execution failed: " + response.ErrorMessage);
			}
			_logger.LogInformation("脚本执行成功: {ScriptName}, ExecuterId: {ExecuterId}", name, response.ExecuterId);
			output["执行结果"] = (wait ? ((object)true) : "结果未知[不等待执行结束]");
			if (!wait || response.Result == null)
			{
				return;
			}
			_logger.LogDebug("脚本执行结果: {Result}", response.Result);
			await Task.Delay(100);
			IEnumerable<object> msgReponses = _scriptExecuterManager.GetMsgReponses(request.ScriptId);
			try
			{
				if (((dynamic)response.Result).Json is string json)
				{
					string text = JObject.Parse(json)["exception"]?.ToString();
					if (text != null && text != string.Empty)
					{
						output["执行结果"] = false;
						output["错误信息"] = text;
						track.SetException(text);
					}
				}
				List<string> list2 = new List<string>();
				foreach (dynamic item in msgReponses)
				{
					if (!(item.LogBodys is IEnumerable<object> enumerable))
					{
						continue;
					}
					foreach (dynamic item2 in enumerable)
					{
						int num = (int)item2.Level;
						if ((uint)(num - 3) <= 2u)
						{
							output["执行结果"] = false;
							track.SetException(string.Format("{0} {1} '{2}'", (object?)item2.Level, (object?)DateTime.Parse(item2.Time.ToString().Replace("\"", "")).ToString("yyyy/MM/dd HH:mm:ss"), (object?)item2.Message?.Replace("\"", "")));
						}
						if (item2.Message != null && item2.Message != string.Empty)
						{
							list2.Add(string.Format("{0} {1} '{2}'", (object?)item2.Level, (object?)DateTime.Parse(item2.Time.ToString().Replace("\"", "")).ToString("yyyy/MM/dd HH:mm:ss"), (object?)item2.Message?.Replace("\"", "")));
						}
					}
				}
				output["执行输出"] = list2;
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, null);
			}
		}
		catch (Exception ex)
		{
			output["执行结果"] = false;
			output["错误信息"] = ex.Message;
			_logger.LogError(ex, "执行脚本时发生异常: {ScriptName}", name);
			throw;
		}
		finally
		{
			track.SetOutput(output);
		}
	}

	private async Task WaitForScriptExecuterReadyAsync(TimeSpan timeout)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		_scriptExecuterManager.ScriptExecuterReady += Handler;
		try
		{
			await tcs.Task.WaitAsync(timeout);
		}
		catch (TimeoutException innerException)
		{
			throw new InvalidOperationException($"脚本执行器未就绪，等待 {timeout.TotalSeconds:0} 秒后仍未连接。", innerException);
		}
		finally
		{
			_scriptExecuterManager.ScriptExecuterReady -= Handler;
		}
		void Handler(object? sender, EventArgs e)
		{
			tcs.TrySetResult(result: true);
		}
	}

	private bool GetWait(List<CMS.Unit.ScheduledTask.Executions.Models.Argument> arguments)
	{
		if (arguments.Count < 2)
		{
			return false;
		}
		string expression = arguments[1].Expression;
		if (string.IsNullOrWhiteSpace(expression))
		{
			return false;
		}
		return bool.Parse(expression);
	}

	private string GetScriptName(CMS.Unit.ScheduledTask.Executions.Models.Argument argument)
	{
		string name = ExecutorHelper.GetArgumentExpressionValue<Config>(argument, _logger).Name;
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("参数 " + argument.Id + " 的表达式配置的脚本名称为空");
		}
		return name;
	}
}
