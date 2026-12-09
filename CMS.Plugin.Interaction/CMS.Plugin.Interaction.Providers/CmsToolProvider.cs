using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Attributes;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Providers;

/// <summary>
/// CMS工具提供器 - 主类
/// 负责核心配置、会话管理和基础功能
/// </summary>
/// <summary>
/// CmsToolProvider - 辅助方法和验证
/// 包含JSON处理、ID生成、验证等工具方法
/// </summary>
/// <summary>
/// CmsToolProvider - Line Protocol转换逻辑
/// 负责JSON与Line Protocol格式之间的相互转换
/// </summary>
/// <summary>
/// CmsToolProvider - 工具方法实现
/// 包含所有对外提供的工具API
/// </summary>
public class CmsToolProvider : BaseToolProvider
{
	private readonly ICmsService _cmsService;

	private readonly ISessionManager _sessionManager;

	private readonly HashSet<string> _validIsValues;

	private static readonly AsyncLocal<string?> _currentSessionId = new AsyncLocal<string>();

	private static readonly JsonSerializerOptions LineProtocolSerializerOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public override string Name => "CMS Tools";

	public override string Description => "操作CMS页面";

	public CmsToolProvider(ICmsService cmsService, ISessionManager sessionManager)
	{
		_cmsService = cmsService;
		_sessionManager = sessionManager;
		_validIsValues = LoadValidIsValues();
	}

	/// <summary>
	/// 执行工具方法
	/// </summary>
	/// <param name="toolName"></param>
	/// <param name="arguments"></param>
	/// <param name="sessionId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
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
	/// 获取当前会话的视图ID
	/// </summary>
	private async Task<long> GetCurrentViewIdAsync()
	{
		string value = _currentSessionId.Value;
		if (string.IsNullOrEmpty(value))
		{
			throw new InvalidOperationException("SessionId 不能为空");
		}
		ConversationSession conversationSession = await _sessionManager.GetSessionAsync(value);
		if (conversationSession?.SessionMetadata == null)
		{
			throw new InvalidOperationException("会话不存在或没有元数据");
		}
		if (!conversationSession.SessionMetadata.TryGetValue("viewId", out object value2))
		{
			throw new InvalidOperationException("会话中未找到 viewId");
		}
		if (value2 is long)
		{
			return (long)value2;
		}
		if (value2 is string s && long.TryParse(s, out var result))
		{
			return result;
		}
		throw new InvalidOperationException("会话中的 viewId 格式无效");
	}

	/// <summary>
	/// 生成唯一ID
	/// </summary>
	private static string GenerateId()
	{
		string text = DateTimeOffset.Now.ToString("yyyyMMddHHmmss");
		Random random = new Random();
		string text2 = new string((from s in Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz", 4)
			select s[random.Next(s.Length)]).ToArray());
		return text + "_" + text2;
	}

	/// <summary>
	/// 从view.lp文件中加载合法的is值列表
	/// </summary>
	private static HashSet<string> LoadValidIsValues()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "Prompts", "View.lp");
			if (!File.Exists(path))
			{
				return hashSet;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				Match match = Regex.Match(text, "canvas_(?:node|body),is='([^']*)'");
				if (match.Success)
				{
					string value = match.Groups[1].Value;
					if (!string.IsNullOrEmpty(value))
					{
						hashSet.Add(value);
					}
					else
					{
						hashSet.Add("");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Warning: Failed to load valid 'is' values from view.lp: " + ex.Message);
		}
		return hashSet;
	}

	/// <summary>
	/// 验证is值是否合法
	/// </summary>
	private bool IsValidIsValue(string isValue)
	{
		if (_validIsValues.Count == 0)
		{
			return true;
		}
		return _validIsValues.Contains(isValue ?? "");
	}

	/// <summary>
	/// 从JsonDocument获取子节点
	/// </summary>
	private static JsonElement? GetChildNodesFromJson(JsonDocument doc)
	{
		if (doc.RootElement.TryGetProperty("body", out var value) && value.TryGetProperty("childNodes", out var value2))
		{
			return value2;
		}
		return null;
	}

	/// <summary>
	/// 从JsonElement获取字符串属性值
	/// </summary>
	private static string? GetJsonStringValue(JsonElement element, string propertyName)
	{
		if (element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
		{
			return value.GetString();
		}
		return null;
	}

	/// <summary>
	/// 将JsonElement转换为object
	/// </summary>
	private static object JsonElementToObject(JsonElement element)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.String:
			return element.GetString() ?? "";
		case JsonValueKind.Number:
		{
			if (element.TryGetInt32(out var value))
			{
				return value;
			}
			if (element.TryGetDouble(out var value2))
			{
				return value2;
			}
			return element.GetDecimal();
		}
		case JsonValueKind.True:
			return true;
		case JsonValueKind.False:
			return false;
		case JsonValueKind.Array:
			return element.EnumerateArray().Select(JsonElementToObject).ToArray();
		case JsonValueKind.Object:
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			{
				foreach (JsonProperty item in element.EnumerateObject())
				{
					dictionary[item.Name] = JsonElementToObject(item.Value);
				}
				return dictionary;
			}
		}
		case JsonValueKind.Null:
			return null;
		default:
			return element.ToString();
		}
	}

	/// <summary>
	/// 递归深度合并两个字典，将源字典的值合并到目标字典中
	/// </summary>
	/// <param name="target">目标字典（会被修改）</param>
	/// <param name="source">源字典（提供新值）</param>
	private static void DeepMergeDictionaries(Dictionary<string, object> target, Dictionary<string, object> source)
	{
		foreach (KeyValuePair<string, object> item in source)
		{
			if (target.TryGetValue(item.Key, out object value))
			{
				if (value is Dictionary<string, object> target2 && item.Value is Dictionary<string, object> source2)
				{
					DeepMergeDictionaries(target2, source2);
				}
				else
				{
					target[item.Key] = item.Value;
				}
			}
			else
			{
				target[item.Key] = item.Value;
			}
		}
	}

	/// <summary>
	/// 替换style属性中的指定属性值
	/// </summary>
	private static string ReplaceStyleProperty(string line, string propertyName, string oldValue, string newValue, bool useRegex, ref int replacementCount)
	{
		Match match = Regex.Match(line, "style='([^']*)'");
		if (!match.Success)
		{
			return line;
		}
		string text = match.Groups[1].Value;
		string text2 = text;
		string pattern = Regex.Escape(propertyName) + ":([^;]*)";
		Match match2 = Regex.Match(text, pattern);
		if (match2.Success)
		{
			string value = match2.Groups[1].Value;
			string text3;
			if (useRegex)
			{
				try
				{
					text3 = Regex.Replace(value, oldValue, newValue);
				}
				catch (ArgumentException)
				{
					text3 = value.Replace(oldValue, newValue);
				}
			}
			else
			{
				text3 = value.Replace(oldValue, newValue);
			}
			if (text3 != value)
			{
				string replacement = propertyName + ":" + text3;
				text = Regex.Replace(text, pattern, replacement);
				replacementCount++;
			}
		}
		if (text != text2)
		{
			return line.Replace("style='" + text2 + "'", "style='" + text + "'");
		}
		return line;
	}

	/// <summary>
	/// 将JsonDocument转换为Line Protocol格式
	/// </summary>
	private string ConvertToLineProtocol(JsonDocument jsonDoc)
	{
		if (jsonDoc == null || jsonDoc.RootElement.ValueKind != JsonValueKind.Object)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		if (jsonDoc.RootElement.TryGetProperty("body", out var value))
		{
			string text = ConvertNodeToLineProtocol(value, "canvas_body");
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		JsonElement? childNodesFromJson = GetChildNodesFromJson(jsonDoc);
		if (childNodesFromJson.HasValue)
		{
			foreach (JsonElement item in childNodesFromJson.Value.EnumerateArray())
			{
				string text2 = ConvertNodeToLineProtocol(item);
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add(text2);
				}
			}
		}
		return string.Join('\n', list);
	}

	/// <summary>
	/// 将单个节点转换为Line Protocol行
	/// </summary>
	private static string ConvertNodeToLineProtocol(JsonElement node, string prefix = "canvas_node")
	{
		string value = GetJsonStringValue(node, "name") ?? "";
		string value2 = GetJsonStringValue(node, "is") ?? "";
		string value3 = ConvertStyleToString(node);
		string value4 = ConvertPropsToString(node);
		return $"{prefix},is='{value2}',name='{value}',style='{value3}',props='{value4}'";
	}

	/// <summary>
	/// 将样式对象转换为字符串
	/// </summary>
	private static string ConvertStyleToString(JsonElement node)
	{
		if (node.TryGetProperty("style", out var value) && value.ValueKind == JsonValueKind.Object)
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
	/// 将属性对象转换为字符串
	/// </summary>
	private static string ConvertPropsToString(JsonElement node)
	{
		if (node.TryGetProperty("props", out var value) && value.ValueKind == JsonValueKind.Object)
		{
			List<string> list = new List<string>();
			foreach (JsonProperty item in value.EnumerateObject())
			{
				if (item.Name == "text" || item.Name == "expression" || item.Name == "html")
				{
					string text = JsonSerializer.Serialize(item.Value, LineProtocolSerializerOptions);
					list.Add(item.Name + ":" + text);
				}
			}
			return string.Join(";", list);
		}
		return string.Empty;
	}

	/// <summary>
	/// 将Line Protocol转换为JsonDocument
	/// </summary>
	private JsonDocument ConvertFromLineProtocol(string lineProtocol, JsonDocument existingDoc)
	{
		string[] array = lineProtocol.Split('\n', StringSplitOptions.RemoveEmptyEntries);
		JsonElement? bodyNode = null;
		List<JsonElement> list = new List<JsonElement>();
		List<string> list2 = new List<string>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			if (text.StartsWith("canvas_body,"))
			{
				bodyNode = ParseLineProtocolToNode(text, "canvas_body");
			}
			else
			{
				if (!text.StartsWith("canvas_node,"))
				{
					continue;
				}
				JsonElement? jsonElement = ParseLineProtocolToNode(text, "canvas_node");
				if (!jsonElement.HasValue)
				{
					continue;
				}
				if (jsonElement.Value.TryGetProperty("is", out var value))
				{
					string text2 = value.GetString() ?? "";
					if (!IsValidIsValue(text2))
					{
						string value2 = GetJsonStringValue(jsonElement.Value, "name") ?? "未知组件";
						list2.Add($"canvas_node '{value2}': '{text2}'");
					}
					else
					{
						list.Add(jsonElement.Value);
					}
				}
				else
				{
					list.Add(jsonElement.Value);
				}
			}
		}
		if (list2.Any())
		{
			throw new ArgumentException("无效的组件类型(is值): " + string.Join(", ", list2));
		}
		return BuildJsonDocument(bodyNode, list, existingDoc);
	}

	/// <summary>
	/// 构建JsonDocument
	/// </summary>
	private JsonDocument BuildJsonDocument(JsonElement? bodyNode, List<JsonElement> childNodes, JsonDocument existingDoc)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (existingDoc != null)
		{
			foreach (JsonProperty item2 in existingDoc.RootElement.EnumerateObject())
			{
				if (item2.Name != "body")
				{
					dictionary[item2.Name] = JsonElementToObject(item2.Value);
				}
			}
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		if (existingDoc != null && existingDoc.RootElement.TryGetProperty("body", out var value))
		{
			foreach (JsonProperty item3 in value.EnumerateObject())
			{
				if (item3.Name != "childNodes")
				{
					dictionary2[item3.Name] = JsonElementToObject(item3.Value);
				}
			}
		}
		if (bodyNode.HasValue)
		{
			if (bodyNode.Value.TryGetProperty("name", out var value2))
			{
				dictionary2["name"] = value2.GetString() ?? "";
			}
			if (bodyNode.Value.TryGetProperty("is", out var value3))
			{
				dictionary2["is"] = value3.GetString() ?? "";
			}
			if (bodyNode.Value.TryGetProperty("style", out var value4) && JsonElementToObject(value4) is Dictionary<string, object> dictionary3)
			{
				if (dictionary2.TryGetValue("style", out var value5) && value5 is Dictionary<string, object> target)
				{
					DeepMergeDictionaries(target, dictionary3);
				}
				else
				{
					dictionary2["style"] = dictionary3;
				}
			}
			if (bodyNode.Value.TryGetProperty("props", out var value6) && JsonElementToObject(value6) is Dictionary<string, object> dictionary4)
			{
				if (dictionary2.TryGetValue("props", out var value7) && value7 is Dictionary<string, object> target2)
				{
					DeepMergeDictionaries(target2, dictionary4);
				}
				else
				{
					dictionary2["props"] = dictionary4;
				}
			}
		}
		else if (existingDoc == null)
		{
			dictionary2["id"] = GenerateId();
			dictionary2["name"] = "画布";
			dictionary2["is"] = "";
		}
		List<object> list = new List<object>();
		if (existingDoc != null)
		{
			JsonElement? childNodesFromJson = GetChildNodesFromJson(existingDoc);
			if (childNodesFromJson.HasValue)
			{
				foreach (JsonElement item4 in childNodesFromJson.Value.EnumerateArray())
				{
					if (JsonElementToObject(item4) is Dictionary<string, object> item)
					{
						list.Add(item);
					}
				}
			}
		}
		foreach (JsonElement childNode in childNodes)
		{
			string newChildName = GetJsonStringValue(childNode, "name");
			if (string.IsNullOrEmpty(newChildName))
			{
				continue;
			}
			int num = list.FindIndex((object n) => n is Dictionary<string, object> dictionary7 && dictionary7.TryGetValue("name", out var value12) && value12?.ToString() == newChildName);
			if (num >= 0)
			{
				Dictionary<string, object> dictionary5 = list[num] as Dictionary<string, object>;
				Dictionary<string, object> dictionary6 = JsonElementToObject(childNode) as Dictionary<string, object>;
				if (dictionary5 == null || dictionary6 == null)
				{
					continue;
				}
				string? obj = ((!dictionary5.TryGetValue("is", out var value8)) ? "" : value8?.ToString());
				string text = ((!dictionary6.TryGetValue("is", out var value9)) ? "" : value9?.ToString());
				if (obj != text)
				{
					object obj2 = (dictionary5.TryGetValue("id", out var value10) ? value10 : null);
					list[num] = dictionary6;
					if (obj2 != null)
					{
						((Dictionary<string, object>)list[num])["id"] = obj2;
					}
					continue;
				}
				foreach (KeyValuePair<string, object> item5 in dictionary6)
				{
					if (!(item5.Key == "id"))
					{
						if ((item5.Key == "style" || item5.Key == "props") && dictionary5.TryGetValue(item5.Key, out var value11) && value11 is Dictionary<string, object> target3 && item5.Value is Dictionary<string, object> source)
						{
							DeepMergeDictionaries(target3, source);
						}
						else
						{
							dictionary5[item5.Key] = item5.Value;
						}
					}
				}
			}
			else
			{
				list.Add(JsonElementToObject(childNode));
			}
		}
		dictionary2["childNodes"] = list.ToArray();
		dictionary["body"] = dictionary2;
		return JsonDocument.Parse(JsonSerializer.Serialize(dictionary, LineProtocolSerializerOptions));
	}

	/// <summary>
	/// 解析Line Protocol行为节点
	/// </summary>
	private JsonElement? ParseLineProtocolToNode(string line, string expectedPrefix)
	{
		string pattern = expectedPrefix + ",is='([^']*)',name='([^']*)',style='([^']*)',props='([^']*)'";
		Match match = Regex.Match(line, pattern);
		if (!match.Success)
		{
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["id"] = GenerateId(),
			["is"] = match.Groups[1].Value,
			["name"] = match.Groups[2].Value,
			["style"] = new Dictionary<string, object>(),
			["props"] = new Dictionary<string, object>()
		};
		foreach (KeyValuePair<string, object> item in ParseStyleAndProps(match.Groups[3].Value, match.Groups[4].Value))
		{
			dictionary[item.Key] = item.Value;
		}
		return JsonDocument.Parse(JsonSerializer.Serialize(dictionary, LineProtocolSerializerOptions)).RootElement.Clone();
	}

	/// <summary>
	/// 解析样式和属性字符串
	/// </summary>
	private static Dictionary<string, object> ParseStyleAndProps(string styleString, string propsString)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
		if (!string.IsNullOrEmpty(styleString))
		{
			string[] array = styleString.Split(';', StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':', 2);
				if (array2.Length == 2)
				{
					dictionary2[array2[0].Trim()] = array2[1].Trim();
				}
			}
		}
		if (!string.IsNullOrEmpty(propsString))
		{
			string[] array = propsString.Split(';', StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(':', 2);
				if (array3.Length == 2)
				{
					string key = array3[0].Trim();
					string text = array3[1].Trim();
					try
					{
						object obj = JsonSerializer.Deserialize<object>(text, LineProtocolSerializerOptions);
						dictionary3[key] = obj ?? text;
					}
					catch
					{
						dictionary3[key] = text;
					}
				}
			}
		}
		if (dictionary2.Any())
		{
			dictionary["style"] = dictionary2;
		}
		if (dictionary3.Any())
		{
			dictionary["props"] = dictionary3;
		}
		return dictionary;
	}

	[Tool("read_view_content", "读取当前页面组件内容（Line Protocol格式）")]
	public async Task<object> ReadViewContentAsync([ToolParameter("读取的行数限制（可选）")] int? limit = null, [ToolParameter("开始读取的行号（可选，从1开始）")] int? offset = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		long viewId = await GetCurrentViewIdAsync();
		JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
		if (jsonDocument == null)
		{
			return new
			{
				error = "页面不存在或无内容"
			};
		}
		string text = ConvertToLineProtocol(jsonDocument);
		string[] array = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
		if (offset.HasValue)
		{
			int count = Math.Max(0, offset.Value - 1);
			array = array.Skip(count).ToArray();
		}
		if (limit.HasValue)
		{
			array = array.Take(limit.Value).ToArray();
		}
		string content = string.Join('\n', array);
		return new
		{
			viewId = viewId,
			content = content,
			totalLines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length,
			returnedLines = array.Length,
			message = "页面内容读取成功",
			format = "Line Protocol - 每行代表一个组件: canvas_node,is='类型',name='名称',style='样式',props='属性'"
		};
	}

	[Tool("write_view_content", "完全重写当前页面组件内容")]
	public async Task<object> WriteViewContentAsync([ToolParameter("Line Protocol格式的页面内容")] string content, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(content))
		{
			return new
			{
				error = "写入失败: content为空"
			};
		}
		try
		{
			long viewId = await GetCurrentViewIdAsync();
			JsonDocument viewDefaultContent = _cmsService.GetViewDefaultContent();
			JsonDocument content2 = ConvertFromLineProtocol(content, viewDefaultContent);
			if (await _cmsService.SaveViewContentAsync(viewId, content2))
			{
				return new
				{
					viewId = viewId,
					message = "页面内容已完全重写"
				};
			}
			return new
			{
				error = "页面内容写入失败"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "写入失败: " + ex.Message
			};
		}
	}

	[Tool("edit_view_content", "单个替换操作编辑页面内容")]
	public async Task<object> EditViewContentAsync([ToolParameter("要替换的原始文本（Line Protocol行）")] string oldString, [ToolParameter("替换后的新文本（Line Protocol行）")] string newString, [ToolParameter("是否替换所有匹配项（默认false）")] bool replaceAll = false, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(oldString))
		{
			return new
			{
				error = "编辑失败: oldString为空"
			};
		}
		if (oldString == newString)
		{
			return new
			{
				error = "编辑失败: oldString和newString相同"
			};
		}
		try
		{
			long viewId = await GetCurrentViewIdAsync();
			JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
			if (jsonDocument == null)
			{
				return new
				{
					error = "页面不存在"
				};
			}
			string text = ConvertToLineProtocol(jsonDocument);
			string lineProtocol;
			if (replaceAll)
			{
				lineProtocol = text.Replace(oldString, newString);
			}
			else
			{
				int num = text.IndexOf(oldString, StringComparison.Ordinal);
				if (num == -1)
				{
					return new
					{
						error = "未找到要替换的内容"
					};
				}
				lineProtocol = text.Remove(num, oldString.Length).Insert(num, newString);
			}
			JsonDocument content = ConvertFromLineProtocol(lineProtocol, jsonDocument);
			if (await _cmsService.SaveViewContentAsync(viewId, content))
			{
				return new
				{
					viewId = viewId,
					message = "页面内容编辑成功"
				};
			}
			return new
			{
				error = "页面内容编辑失败"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "编辑失败: " + ex.Message
			};
		}
	}

	[Tool("multi_edit_view_content", "批量编辑页面内容")]
	public async Task<object> MultiEditViewContentAsync([ToolParameter("编辑操作数组，每个操作包含oldString, newString, replaceAll(可选)")] object[] edits, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (edits.Length == 0)
		{
			return new
			{
				error = "多重编辑失败: edits为空"
			};
		}
		try
		{
			long viewId = await GetCurrentViewIdAsync();
			JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
			if (jsonDocument == null)
			{
				return new
				{
					error = "页面不存在"
				};
			}
			string text = ConvertToLineProtocol(jsonDocument);
			for (int i = 0; i < edits.Length; i++)
			{
				if (!(edits[i] is JsonElement element))
				{
					continue;
				}
				Dictionary<string, object> dictionary = element.Deserialize<Dictionary<string, object>>();
				if (dictionary == null || !dictionary.TryGetValue("oldString", out var value) || !dictionary.TryGetValue("newString", out var value2))
				{
					continue;
				}
				string text2 = value?.ToString() ?? "";
				string text3 = value2?.ToString() ?? "";
				bool flag = dictionary.TryGetValue("replaceAll", out var value3) && Convert.ToBoolean(value3.ToString());
				if (string.IsNullOrEmpty(text2) || text2 == text3)
				{
					continue;
				}
				if (flag)
				{
					text = text.Replace(text2, text3);
					continue;
				}
				int num = text.IndexOf(text2, StringComparison.Ordinal);
				if (num != -1)
				{
					text = text.Remove(num, text2.Length).Insert(num, text3);
				}
			}
			JsonDocument content = ConvertFromLineProtocol(text, jsonDocument);
			if (await _cmsService.SaveViewContentAsync(viewId, content))
			{
				return new
				{
					viewId = viewId,
					appliedEdits = edits.Length,
					message = "页面内容批量编辑成功"
				};
			}
			return new
			{
				error = "页面内容批量编辑失败"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "多重编辑失败: " + ex.Message
			};
		}
	}

	[Tool("search_view_content", "在当前页面中搜索组件内容")]
	public async Task<object> SearchViewContentAsync([ToolParameter("搜索关键词（支持普通文本和正则表达式匹配Line Protocol行内容）")] string keyword, [ToolParameter("是否使用正则表达式匹配（默认false为普通文本匹配）")] bool useRegex = false, CancellationToken cancellationToken = default(CancellationToken))
	{
		long viewId = await GetCurrentViewIdAsync();
		JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
		if (jsonDocument == null)
		{
			return new
			{
				error = "页面不存在或无组件内容"
			};
		}
		string text = ConvertToLineProtocol(jsonDocument);
		if (string.IsNullOrEmpty(text))
		{
			return new
			{
				error = "页面不存在或无组件内容"
			};
		}
		string[] array = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>();
		try
		{
			if (useRegex)
			{
				Regex regex = new Regex(keyword, RegexOptions.IgnoreCase | RegexOptions.Compiled);
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (regex.IsMatch(text2))
					{
						list.Add(text2.Trim());
					}
				}
			}
			else
			{
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (text3.Contains(keyword, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text3.Trim());
					}
				}
			}
		}
		catch (ArgumentException ex)
		{
			return new
			{
				error = "正则表达式语法错误: " + ex.Message
			};
		}
		if (list.Count == 0)
		{
			return new
			{
				viewId = viewId,
				keyword = keyword,
				matchCount = 0,
				message = "未找到匹配的组件"
			};
		}
		return new
		{
			viewId = viewId,
			keyword = keyword,
			useRegex = useRegex,
			matchCount = list.Count,
			matchingLines = list.ToArray(),
			message = $"搜索完成，找到 {list.Count} 个匹配的Line Protocol行{(useRegex ? "（正则匹配）" : "（文本匹配）")}"
		};
	}

	[Tool("batch_replace_property", "批量替换Line Protocol中指定style属性的值")]
	public async Task<object> BatchReplacePropertyAsync([ToolParameter("要替换的style属性名")] string propertyName, [ToolParameter("原始值（要被替换的值）")] string oldValue, [ToolParameter("新值（替换后的值）")] string newValue, [ToolParameter("是否使用正则表达式匹配，默认false")] bool useRegex = false, [ToolParameter("组件类型过滤（可选，仅处理指定is值的组件）")] string? componentTypeFilter = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 2;
		try
		{
			long viewId = await GetCurrentViewIdAsync();
			JsonDocument jsonDocument = await _cmsService.GetViewContentAsync(viewId);
			if (jsonDocument == null)
			{
				return new
				{
					error = "页面不存在或无内容"
				};
			}
			string[] array = ConvertToLineProtocol(jsonDocument).Split('\n', StringSplitOptions.RemoveEmptyEntries);
			int replacementCount = 0;
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = text;
				if (!text.StartsWith("canvas_node,"))
				{
					list.Add(text2);
					continue;
				}
				if (!string.IsNullOrEmpty(componentTypeFilter))
				{
					Match match = Regex.Match(text, "is='([^']*)'");
					if (!match.Success || match.Groups[1].Value != componentTypeFilter)
					{
						list.Add(text2);
						continue;
					}
				}
				text2 = ReplaceStyleProperty(text2, propertyName, oldValue, newValue, useRegex, ref replacementCount);
				list.Add(text2);
			}
			if (replacementCount > 0)
			{
				string lineProtocol = string.Join('\n', list);
				JsonDocument content = ConvertFromLineProtocol(lineProtocol, jsonDocument);
				return new
				{
					viewId = viewId,
					success = await _cmsService.SaveViewContentAsync(viewId, content),
					replacementCount = replacementCount,
					propertyName = propertyName,
					oldValue = oldValue,
					newValue = newValue,
					componentTypeFilter = componentTypeFilter,
					useRegex = useRegex,
					message = $"批量替换完成，共替换了 {replacementCount} 处 style.{propertyName} 属性值"
				};
			}
			return new
			{
				viewId = viewId,
				success = true,
				replacementCount = 0,
				propertyName = propertyName,
				oldValue = oldValue,
				newValue = newValue,
				componentTypeFilter = componentTypeFilter,
				useRegex = useRegex,
				message = "未找到匹配的属性值，无需替换"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "批量替换属性时发生错误: " + ex.Message
			};
		}
	}

	[Tool("clear_view_content", "清空当前页面的所有组件内容")]
	public async Task<object> ClearViewContentAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		_ = 1;
		try
		{
			long viewId = await GetCurrentViewIdAsync();
			JsonDocument viewDefaultContent = _cmsService.GetViewDefaultContent();
			if (await _cmsService.SaveViewContentAsync(viewId, viewDefaultContent))
			{
				return new
				{
					viewId = viewId,
					message = "页面内容已清空，所有组件已移除"
				};
			}
			return new
			{
				error = "清空页面内容失败"
			};
		}
		catch (Exception ex)
		{
			return new
			{
				error = "清空失败: " + ex.Message
			};
		}
	}
}
