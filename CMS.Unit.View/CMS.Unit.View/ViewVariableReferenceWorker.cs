using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.StaticStore;
using CMS.Unit.View.Models;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.View;

public class ViewVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 页面模块 = "页面模块";

	private const string 组件 = "组件";

	private const string 事件动作 = "事件动作";

	private readonly IViewNodeRepository _viewNodeRepository;

	private readonly IViewInfoRepository _viewInfoRepository;

	private readonly EventStoreService<ConfigDbContext> _eventStoreService;

	private readonly ILogger<ViewVariableReferenceWorker> _logger;

	private readonly string[] ReplaceKeys = new string[2] { "props", "expression" };

	public ViewVariableReferenceWorker(IViewInfoRepository viewInfoRepository, ILogger<ViewVariableReferenceWorker> logger, IViewNodeRepository viewNodeRepository, EventStoreService<ConfigDbContext> eventStoreService)
	{
		_viewInfoRepository = viewInfoRepository ?? throw new ArgumentNullException("viewInfoRepository");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_viewNodeRepository = viewNodeRepository ?? throw new ArgumentNullException("viewNodeRepository");
		_eventStoreService = eventStoreService ?? throw new ArgumentNullException("eventStoreService");
	}

	public string GetModuleName()
	{
		return "页面模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "组件", "事件动作" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		return (await FindViewInfoVariableReference(variablenNames)).Concat(await FindGlobalEventVariableReference(variablenNames)).ToList();
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		await RedirectViewInfoVariableReference(variablenNamePairs);
		await RedirecGlobalEventVariableReference(variablenNamePairs);
	}

	private async Task<List<VariableReferenceRecord>> FindViewInfoVariableReference(List<string> variableNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		(await _viewNodeRepository.GetAllAsync()).ToList().ForEach((ViewNode viewNode) =>
		{
			try
			{
				if (viewNode.Type != ViewNodeType.Directory)
				{
					ViewInfo viewInfo = _viewInfoRepository.Find(viewNode.Id);
					if (viewInfo != null)
					{
						ViewContent viewContentObject = JsonSerializer.Deserialize<ViewContent>(viewInfo.Content);
						if (viewContentObject != null && viewContentObject.Root != null)
						{
							List<ViewContentCanvasNode> allChildren = new List<ViewContentCanvasNode>();
							if (viewContentObject.Root.ChildNodes != null && viewContentObject.Root.ChildNodes.Length != 0)
							{
								viewContentObject.Root.ChildNodes.ToList().ForEach((ViewContentCanvasNode node) =>
								{
									node.ParentNode = viewContentObject.Root;
									RecursionAddChildnodes(node, ref allChildren);
								});
							}
							GetComponentMatchChildNodes(variableNames, allChildren).ToList().ForEach((KeyValuePair<string, List<ViewContentCanvasNode>> item) =>
							{
								_ = string.Empty;
								result.AddRange(item.Value.Select((ViewContentCanvasNode x) => new VariableReferenceRecord
								{
									Key = item.Key,
									ModuleName = "页面模块",
									GroupName = viewNode.Name,
									Type = "组件",
									LocationDescription = RecursionGetNodesLocationDescription(x)
								}));
							});
							GetEventMatchEventBlocks(variableNames, allChildren).ToList().ForEach((KeyValuePair<string, List<ViewContentEventBlock>> item) =>
							{
								result.AddRange(item.Value.Select((ViewContentEventBlock x) => new VariableReferenceRecord
								{
									Key = item.Key,
									ModuleName = "页面模块",
									GroupName = viewNode.Name,
									Type = "事件动作",
									LocationDescription = x.ParentNode?.Name + " - " + x.Event?.GetString("name")
								}));
							});
							GetEventMatchEventBlocks(variableNames, new ViewContentCanvasNode[1] { viewContentObject.Root }).ToList().ForEach((KeyValuePair<string, List<ViewContentEventBlock>> item) =>
							{
								result.AddRange(item.Value.Select((ViewContentEventBlock x) => new VariableReferenceRecord
								{
									Key = item.Key,
									ModuleName = "页面模块",
									GroupName = viewNode.Name,
									Type = "事件动作",
									LocationDescription = (x.Event?.GetString("name") ?? string.Empty)
								}));
							});
						}
					}
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "解析匹配画面<" + viewNode.Name + ">变量引用发生异常");
			}
		});
		return result;
	}

	private async Task<List<VariableReferenceRecord>> FindGlobalEventVariableReference(List<string> variableNames)
	{
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		(await _eventStoreService.GetAllAsync()).ToList().ForEach((EventStore eventStore) =>
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(eventStore.Value))
				{
					ViewContentEventBlock[] array = JsonSerializer.Deserialize<ViewContentEventBlock[]>(eventStore.Value);
					if (array != null && array.Length != 0)
					{
						foreach (string name in variableNames)
						{
							List<ViewContentEventBlock> source = MatchEventBlocks(name, array);
							result.AddRange(source.Select((ViewContentEventBlock x) => new VariableReferenceRecord
							{
								Key = name,
								ModuleName = "页面模块",
								GroupName = "全局事件",
								Type = "事件动作",
								LocationDescription = (x.Event?.GetString("name") ?? string.Empty)
							}));
						}
						return;
					}
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "解析匹配全局事件变量引用发生异常");
			}
		});
		return result;
	}

	private async Task RedirectViewInfoVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		IEnumerable<ViewInfo> source = await _viewInfoRepository.GetAllAsync();
		List<ViewInfo> matchView = new List<ViewInfo>();
		source.ToList().ForEach((ViewInfo p) =>
		{
			if (!string.IsNullOrWhiteSpace(p.Content))
			{
				string text = ReplaceContentVariables(p.Content, variablenNamePairs);
				if (p.Content != text)
				{
					p.Content = text;
					matchView.Add(p);
				}
			}
		});
		await _viewInfoRepository.UpdateRangeAsync(matchView);
	}

	private async Task RedirecGlobalEventVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		IEnumerable<EventStore> source = await _eventStoreService.GetAllAsync();
		List<EventStore> matchEventStroe = new List<EventStore>();
		source.ToList().ForEach((EventStore eventStore) =>
		{
			if (!string.IsNullOrWhiteSpace(eventStore.Value))
			{
				string text = ReplaceContentVariables(eventStore.Value, variablenNamePairs);
				if (eventStore.Value != text)
				{
					eventStore.Value = text;
					matchEventStroe.Add(eventStore);
				}
			}
		});
		await _eventStoreService.UpdateRangeAsync(matchEventStroe);
	}

	private string ReplaceContentVariables(string content, Dictionary<string, string> variablenNamePairs)
	{
		JsonNode jsonNode = JsonNode.Parse(content);
		if (jsonNode == null)
		{
			return content;
		}
		try
		{
			RecursiveReplaceJsonNode(jsonNode, needReplace: false, (string value) =>
			{
				foreach (KeyValuePair<string, string> variablenNamePair in variablenNamePairs)
				{
					value = TriggerExpressionHelper.ReplaceVariables(value, variablenNamePair.Key, variablenNamePair.Value);
				}
				return value;
			});
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "重命名变量名异常");
		}
		return jsonNode.ToJsonString();
	}

	private Dictionary<string, List<ViewContentCanvasNode>> GetComponentMatchChildNodes(List<string> names, IEnumerable<ViewContentCanvasNode> nodes)
	{
		Dictionary<string, List<ViewContentCanvasNode>> dictionary = new Dictionary<string, List<ViewContentCanvasNode>>();
		foreach (string name in names)
		{
			dictionary.Add(name, MatchChildNodes(name, nodes));
		}
		return dictionary;
	}

	private List<ViewContentCanvasNode> MatchChildNodes(string name, IEnumerable<ViewContentCanvasNode> nodes)
	{
		List<ViewContentCanvasNode> list = new List<ViewContentCanvasNode>();
		foreach (ViewContentCanvasNode node in nodes)
		{
			if (node.PropsValues == null)
			{
				node.PropsValues = new List<string>();
				if (node.Props.HasValue)
				{
					RecursiveSearchJsonElement(node.Props.Value, null, node.PropsValues);
				}
			}
			if (node.PropsValues.Any((string x) => TriggerExpressionHelper.ContainsVariable(x, name)))
			{
				list.Add(node);
			}
		}
		return list;
	}

	private Dictionary<string, List<ViewContentEventBlock>> GetEventMatchEventBlocks(List<string> names, IEnumerable<ViewContentCanvasNode> nodes)
	{
		Dictionary<string, List<ViewContentEventBlock>> dictionary = new Dictionary<string, List<ViewContentEventBlock>>();
		IEnumerable<ViewContentCanvasNode> source = nodes.Where((ViewContentCanvasNode x) => x.Blocks != null && x.Blocks.Length != 0);
		foreach (string name in names)
		{
			dictionary.Add(name, source.SelectMany((ViewContentCanvasNode node) => MatchEventBlocks(name, node.Blocks, node)).ToList());
		}
		return dictionary;
	}

	private List<ViewContentEventBlock> MatchEventBlocks(string name, ViewContentEventBlock[] blocks, ViewContentCanvasNode? parentNode = null)
	{
		string targetPropertyName = "expression";
		List<ViewContentEventBlock> list = new List<ViewContentEventBlock>();
		foreach (ViewContentEventBlock viewContentEventBlock in blocks)
		{
			viewContentEventBlock.ParentNode = parentNode;
			if (viewContentEventBlock.ExpressionValues == null)
			{
				viewContentEventBlock.ExpressionValues = new List<string>();
				if (viewContentEventBlock.Children.HasValue)
				{
					RecursiveSearchJsonElement(viewContentEventBlock.Children.Value, targetPropertyName, viewContentEventBlock.ExpressionValues);
				}
				if (viewContentEventBlock.Event.HasValue)
				{
					RecursiveSearchJsonElement(viewContentEventBlock.Event.Value, targetPropertyName, viewContentEventBlock.ExpressionValues);
				}
			}
			if (viewContentEventBlock.ExpressionValues.Any((string x) => TriggerExpressionHelper.ContainsVariable(x, name)))
			{
				list.Add(viewContentEventBlock);
			}
		}
		return list;
	}

	private void RecursionAddChildnodes(ViewContentCanvasNode node, ref List<ViewContentCanvasNode> result)
	{
		result.Add(node);
		ViewContentCanvasNode[] childNodes = node.ChildNodes;
		if (childNodes != null && childNodes.Length != 0)
		{
			ViewContentCanvasNode[] array = childNodes;
			foreach (ViewContentCanvasNode viewContentCanvasNode in array)
			{
				viewContentCanvasNode.ParentNode = node;
				RecursionAddChildnodes(viewContentCanvasNode, ref result);
			}
		}
	}

	private string RecursionGetNodesLocationDescription(ViewContentCanvasNode node, string result = "")
	{
		result = (string.IsNullOrEmpty(result) ? (node.Name ?? string.Empty) : (node.Name + " - " + result));
		if (node.ParentNode != null)
		{
			result = RecursionGetNodesLocationDescription(node.ParentNode, result);
		}
		return result;
	}

	private void RecursiveSearchJsonElement(JsonElement element, string? targetPropertyName, List<string> targetPropertyValues)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.Object:
		{
			foreach (JsonProperty item in element.EnumerateObject())
			{
				if ((string.IsNullOrWhiteSpace(targetPropertyName) || item.Name == targetPropertyName) && item.Value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(item.Value.GetString()))
				{
					targetPropertyValues.Add(item.Value.GetString());
				}
				RecursiveSearchJsonElement(item.Value, targetPropertyName, targetPropertyValues);
			}
			break;
		}
		case JsonValueKind.Array:
		{
			foreach (JsonElement item2 in element.EnumerateArray())
			{
				RecursiveSearchJsonElement(item2, targetPropertyName, targetPropertyValues);
			}
			break;
		}
		}
	}

	private void RecursiveReplaceJsonNode(JsonNode node, bool needReplace, Func<string, string> replaceFunc)
	{
		if (!(node is JsonObject jsonObject))
		{
			if (!(node is JsonArray jsonArray))
			{
				return;
			}
			{
				foreach (JsonNode item in jsonArray)
				{
					if (item != null)
					{
						JsonValueKind valueKind = item.GetValueKind();
						if (valueKind == JsonValueKind.Object || valueKind == JsonValueKind.Array)
						{
							RecursiveReplaceJsonNode(item, needReplace, replaceFunc);
						}
					}
				}
				return;
			}
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, JsonNode> item2 in jsonObject)
		{
			if (item2.Value == null)
			{
				continue;
			}
			JsonValueKind valueKind2 = item2.Value.GetValueKind();
			if (needReplace || Enumerable.Contains(ReplaceKeys, item2.Key))
			{
				if (!needReplace)
				{
					needReplace = true;
				}
				if (valueKind2 == JsonValueKind.String && item2.Value is JsonValue jsonValue && jsonValue.TryGetValue<string>(out string value) && !string.IsNullOrWhiteSpace(value))
				{
					string text = replaceFunc(value);
					if (text != value)
					{
						dictionary[item2.Key] = text;
					}
					continue;
				}
			}
			if (valueKind2 == JsonValueKind.Object || valueKind2 == JsonValueKind.Array)
			{
				RecursiveReplaceJsonNode(item2.Value, needReplace, replaceFunc);
			}
		}
		foreach (KeyValuePair<string, string> item3 in dictionary)
		{
			jsonObject[item3.Key] = replaceFunc(item3.Value);
		}
	}
}
