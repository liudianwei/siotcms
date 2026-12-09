using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Attributes;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Interaction.Providers;

/// <summary>
/// 智能绑定工具提供器
/// </summary>
public class SmartBindingToolProvider : BaseToolProvider
{
	private readonly ISessionManager _sessionManager;

	private readonly ICmsService _cmsService;

	private readonly ILogger<SmartBindingToolProvider> _logger;

	private static readonly AsyncLocal<string?> _currentSessionId = new AsyncLocal<string>();

	public override string Name => "Smart Binding Tools";

	public override string Description => "智能变量绑定工具";

	public SmartBindingToolProvider(ISessionManager sessionManager, ICmsService cmsService, ILogger<SmartBindingToolProvider> logger)
	{
		_sessionManager = sessionManager;
		_cmsService = cmsService;
		_logger = logger;
	}

	public override async Task<object> ExecuteToolAsync(string toolName, Dictionary<string, object>? arguments, string? sessionId = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_currentSessionId.Value = sessionId;
		try
		{
			return await base.ExecuteToolAsync(toolName, arguments, sessionId, cancellationToken);
		}
		finally
		{
			_currentSessionId.Value = null;
		}
	}

	/// <summary>
	/// 提交绑定建议
	/// </summary>
	[Tool("submit_binding_suggestions", "提交组件变量绑定建议")]
	public async Task<object> SubmitBindingSuggestionsAsync([ToolParameter("绑定建议数组,每个建议包含: componentName, componentMeaning, suggestedVariable, suggestedInformation, status(0=Success,1=Warning,2=Error)")] object[] suggestions, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 2;
		try
		{
			string value = _currentSessionId.Value;
			if (string.IsNullOrEmpty(value))
			{
				return new
				{
					error = "SessionId 不能为空"
				};
			}
			ConversationSession session = await _sessionManager.GetSessionAsync(value);
			if (session == null)
			{
				return new
				{
					error = "会话不存在"
				};
			}
			Dictionary<string, string> nameToIdMap = new Dictionary<string, string>();
			long? currentViewId = GetCurrentViewId(session);
			if (currentViewId.HasValue)
			{
				nameToIdMap = await GetComponentNameToIdMapAsync(currentViewId.Value);
			}
			List<AgentVariableSuggestion> parsedSuggestions = new List<AgentVariableSuggestion>();
			int filteredCount = 0;
			for (int i = 0; i < suggestions.Length; i++)
			{
				if (!(suggestions[i] is JsonElement element))
				{
					continue;
				}
				try
				{
					AgentVariableSuggestion agentVariableSuggestion = ParseSuggestion(element, nameToIdMap);
					if (agentVariableSuggestion != null)
					{
						parsedSuggestions.Add(agentVariableSuggestion);
					}
					else
					{
						filteredCount++;
					}
				}
				catch (Exception exception)
				{
					_logger.LogWarning(exception, "解析建议失败，跳过");
					filteredCount++;
				}
			}
			if (parsedSuggestions.Count == 0)
			{
				return new
				{
					error = "没有有效的绑定建议"
				};
			}
			Dictionary<string, object> dictionary = session.SessionMetadata ?? new Dictionary<string, object>();
			dictionary["smartBindingSuggestions"] = parsedSuggestions;
			ConversationSession session2 = session with
			{
				SessionMetadata = dictionary
			};
			await _sessionManager.UpdateSessionAsync(session2);
			string text = $"已保存 {parsedSuggestions.Count} 个绑定建议到会话中";
			if (filteredCount > 0)
			{
				text += $"，已过滤 {filteredCount} 个无效组件";
			}
			return new
			{
				success = true,
				suggestionCount = parsedSuggestions.Count,
				filteredCount = filteredCount,
				message = text
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "提交绑定建议失败: " + ex.Message
			};
		}
	}

	/// <summary>
	/// 解析建议数据
	/// </summary>
	/// <param name="element">JSON元素</param>
	/// <param name="nameToIdMap">组件名称到ID的映射</param>
	/// <returns>解析后的建议，如果无效则返回null</returns>
	private AgentVariableSuggestion? ParseSuggestion(JsonElement element, Dictionary<string, string> nameToIdMap)
	{
		if (element.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		string text = (element.TryGetProperty("componentName", out var value) ? value.GetString() : null);
		string text2 = (element.TryGetProperty("componentMeaning", out var value2) ? value2.GetString() : null);
		string text3 = (element.TryGetProperty("suggestedVariable", out var value3) ? value3.GetString() : null);
		string text4 = (element.TryGetProperty("suggestedInformation", out var value4) ? value4.GetString() : null);
		AgentVariableSuggestionStatus status = AgentVariableSuggestionStatus.Success;
		if (element.TryGetProperty("status", out var value5))
		{
			AgentVariableSuggestionStatus result;
			if (value5.ValueKind == JsonValueKind.Number)
			{
				status = (AgentVariableSuggestionStatus)value5.GetInt32();
			}
			else if (value5.ValueKind == JsonValueKind.String && Enum.TryParse<AgentVariableSuggestionStatus>(value5.GetString(), ignoreCase: true, out result))
			{
				status = result;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!nameToIdMap.TryGetValue(text, out string value6))
		{
			_logger.LogWarning("找不到组件名称对应的ID: {ComponentName}", text);
			return null;
		}
		return new AgentVariableSuggestion(status, value6, text, text2 ?? "", text3 ?? "", text4 ?? "");
	}

	/// <summary>
	/// 获取当前会话的视图ID
	/// </summary>
	private long? GetCurrentViewId(ConversationSession session)
	{
		if (session?.SessionMetadata == null)
		{
			return null;
		}
		if (!session.SessionMetadata.TryGetValue("viewId", out object value))
		{
			return null;
		}
		if (value is long)
		{
			return (long)value;
		}
		if (value is string s && long.TryParse(s, out var result))
		{
			return result;
		}
		if (value is JsonElement jsonElement)
		{
			if (jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetInt64(out var value2))
			{
				return value2;
			}
			if (jsonElement.ValueKind == JsonValueKind.String && long.TryParse(jsonElement.GetString(), out var result2))
			{
				return result2;
			}
		}
		return null;
	}

	/// <summary>
	/// 获取页面中组件名称到ID的映射
	/// </summary>
	private async Task<Dictionary<string, string>> GetComponentNameToIdMapAsync(long viewId)
	{
		Dictionary<string, string> nameToIdMap = new Dictionary<string, string>();
		try
		{
			JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
			if (jsonDocument == null)
			{
				return nameToIdMap;
			}
			if (jsonDocument.RootElement.TryGetProperty("body", out var value) && value.TryGetProperty("childNodes", out var value2) && value2.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value2.EnumerateArray())
				{
					CollectComponentNameToId(item, nameToIdMap);
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "获取页面组件映射失败: ViewId={ViewId}", viewId);
		}
		return nameToIdMap;
	}

	/// <summary>
	/// 递归收集组件名称到ID的映射
	/// </summary>
	private void CollectComponentNameToId(JsonElement component, Dictionary<string, string> nameToIdMap)
	{
		try
		{
			bool flag = component.TryGetProperty("id", out var value);
			bool flag2 = component.TryGetProperty("name", out var value2);
			if (flag & flag2)
			{
				string text = value.GetString();
				string text2 = value2.GetString();
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					if (!nameToIdMap.ContainsKey(text2))
					{
						nameToIdMap[text2] = text;
					}
					else
					{
						_logger.LogWarning("发现重复的组件名称: {ComponentName}, 已存在ID: {ExistingId}, 新ID: {NewId}", text2, nameToIdMap[text2], text);
					}
				}
			}
			if (!component.TryGetProperty("childNodes", out var value3) || value3.ValueKind != JsonValueKind.Array)
			{
				return;
			}
			foreach (JsonElement item in value3.EnumerateArray())
			{
				CollectComponentNameToId(item, nameToIdMap);
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "收集组件映射时出错");
		}
	}
}
