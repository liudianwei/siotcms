using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.Interaction.Services;

/// <summary>
/// 智能变量绑定服务
/// </summary>
public class SmartBindingService
{
	private readonly IVariableQueryService _variableQueryService;

	private readonly ICmsService _cmsService;

	private readonly ILogger<SmartBindingService> _logger;

	public SmartBindingService(IVariableQueryService variableQueryService, ICmsService cmsService, ILogger<SmartBindingService> logger)
	{
		_variableQueryService = variableQueryService;
		_cmsService = cmsService;
		_logger = logger;
	}

	/// <summary>
	/// 构建智能绑定系统提示词
	/// </summary>
	public async Task<string> BuildSmartBindingPromptAsync(List<string> refVariableTunnels, long viewId, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 1;
		try
		{
			string template = LoadPromptTemplate();
			string variablesSection = await BuildVariablesSectionAsync(refVariableTunnels, cancellationToken);
			string newValue = await BuildComponentsSectionAsync(viewId, cancellationToken);
			return template.Replace("{VARIABLES}", variablesSection).Replace("{COMPONENTS}", newValue);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "构建智能绑定提示词失败");
			throw;
		}
	}

	/// <summary>
	/// 加载提示词模板
	/// </summary>
	private string LoadPromptTemplate()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Prompts", "SmartBindingPrompt.md");
		if (!File.Exists(text))
		{
			throw new FileNotFoundException("智能绑定提示词模板文件不存在: " + text);
		}
		return File.ReadAllText(text);
	}

	/// <summary>
	/// 构建变量列表部分
	/// </summary>
	private async Task<string> BuildVariablesSectionAsync(List<string> refVariableTunnels, CancellationToken cancellationToken)
	{
		StringBuilder sb = new StringBuilder();
		int variableCount = 0;
		foreach (string refTunnel in refVariableTunnels)
		{
			string[] array = refTunnel.Split('-');
			if (array.Length != 2)
			{
				_logger.LogWarning("无效的引用格式: {RefTunnel}", refTunnel);
				continue;
			}
			string text = array[0];
			if (!int.TryParse(array[1], out var id))
			{
				_logger.LogWarning("无效的ID格式: {RefTunnel}", refTunnel);
				continue;
			}
			try
			{
				if (text == "Tunnel")
				{
					VarTag[] tags = await _variableQueryService.FindTagListAsync(id);
					if (tags != null && tags.Length != 0)
					{
						string path = (await _variableQueryService.FindTunnelAsync(id))?.Name ?? $"Tunnel{id}";
						VarTag[] array2 = tags;
						foreach (VarTag varTag in array2)
						{
							AppendVariableInfo(sb, varTag.Name, varTag.DataType.ToString(), varTag.Description, path);
							variableCount++;
						}
					}
				}
				else
				{
					if (!(text == "Group"))
					{
						continue;
					}
					IVariableQueryService variableQueryService = _variableQueryService;
					int? groupId = id;
					VarTag[] tags = await variableQueryService.FindTagListAsync(null, groupId);
					if (tags != null && tags.Length != 0)
					{
						VarGroup group = await _variableQueryService.FindGroupAsync(id);
						string path2 = BuildGroupPath(((group == null) ? null : (await _variableQueryService.FindTunnelAsync(group.TunnelId)))?.Name, group?.Name, id);
						VarTag[] array2 = tags;
						foreach (VarTag varTag2 in array2)
						{
							AppendVariableInfo(sb, varTag2.Name, varTag2.DataType.ToString(), varTag2.Description, path2);
							variableCount++;
						}
					}
					continue;
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "查询变量失败: {RefTunnel}", refTunnel);
			}
		}
		if (variableCount == 0)
		{
			return "**注意**: 当前没有可用的变量。";
		}
		return sb.ToString();
	}

	/// <summary>
	/// 添加变量信息到字符串构建器
	/// </summary>
	private void AppendVariableInfo(StringBuilder sb, string name, string dataType, string? description, string path)
	{
		string text = $"- name:`{name}`, type:`{dataType}`, path:`{path}`";
		if (!string.IsNullOrEmpty(description))
		{
			text = text + ", description:`" + description + "`";
		}
		sb.AppendLine(text);
	}

	/// <summary>
	/// 构建Group路径
	/// </summary>
	private string BuildGroupPath(string? tunnelName, string? groupName, int groupId)
	{
		if (!string.IsNullOrEmpty(tunnelName) && !string.IsNullOrEmpty(groupName))
		{
			return tunnelName + "." + groupName;
		}
		if (string.IsNullOrEmpty(tunnelName))
		{
			return $"Group{groupId}";
		}
		return $"{tunnelName}.Group{groupId}";
	}

	/// <summary>
	/// 构建组件列表部分
	/// </summary>
	private async Task<string> BuildComponentsSectionAsync(long viewId, CancellationToken cancellationToken)
	{
		StringBuilder sb = new StringBuilder();
		int componentCount = 0;
		try
		{
			JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
			if (jsonDocument == null)
			{
				return "**注意**: 页面不存在或无内容。";
			}
			if (jsonDocument.RootElement.TryGetProperty("body", out var value) && value.TryGetProperty("childNodes", out var value2) && value2.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement item in value2.EnumerateArray())
				{
					ProcessComponent(item, sb, ref componentCount);
				}
			}
			if (componentCount == 0)
			{
				return "**注意**: 页面中没有找到可绑定的组件。";
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "查询页面组件失败: ViewId={ViewId}", viewId);
			return "**错误**: 查询页面组件失败 - " + ex.Message;
		}
		return sb.ToString();
	}

	/// <summary>
	/// 处理组件,递归查找
	/// </summary>
	private void ProcessComponent(JsonElement component, StringBuilder sb, ref int componentCount)
	{
		try
		{
			if (component.TryGetProperty("is", out var value))
			{
				string text = value.GetString();
				switch (text)
				{
				case "StaticText":
				case "NumberShow":
				case "NumberInput":
				case "ReadWriteInput":
				{
					string value2 = (component.TryGetProperty("name", out var value3) ? value3.GetString() : "未命名");
					string value4 = ConvertComponentStyleToString(component);
					string value5 = ConvertComponentPropsToString(component);
					string value6 = $"component,name='{value2}',is='{text}',style='{value4}',props='{value5}'";
					sb.AppendLine(value6);
					componentCount++;
					break;
				}
				}
			}
			if (!component.TryGetProperty("childNodes", out var value7) || value7.ValueKind != JsonValueKind.Array)
			{
				return;
			}
			foreach (JsonElement item in value7.EnumerateArray())
			{
				ProcessComponent(item, sb, ref componentCount);
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "处理组件时出错");
		}
	}

	/// <summary>
	/// 将组件样式对象转换为字符串 (LineProtocol格式)
	/// </summary>
	private static string ConvertComponentStyleToString(JsonElement component)
	{
		if (component.TryGetProperty("style", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			List<string> list = new List<string>();
			foreach (JsonProperty item in value.EnumerateObject())
			{
				string text = ((item.Value.ValueKind == JsonValueKind.String) ? item.Value.GetString() : item.Value.ToString());
				list.Add(item.Name + ":" + text);
			}
			return string.Join(";", list);
		}
		return string.Empty;
	}

	/// <summary>
	/// 将组件属性对象转换为字符串 (LineProtocol格式)
	/// </summary>
	private static string ConvertComponentPropsToString(JsonElement component)
	{
		if (component.TryGetProperty("props", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			List<string> list = new List<string>();
			foreach (JsonProperty item in value.EnumerateObject())
			{
				if (item.Name == "text" || item.Name == "expression" || item.Name == "html")
				{
					string text = JsonSerializer.Serialize(item.Value);
					list.Add(item.Name + ":" + text);
				}
			}
			return string.Join(";", list);
		}
		return string.Empty;
	}
}
