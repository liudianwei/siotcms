using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace CMS.Plugin.Interaction.Services;

public class AgentService : IAgent
{
	private readonly IToolRegistryFactory _toolRegistryFactory;

	private readonly ISessionManager _sessionManager;

	private readonly AgentOptions _openAiOptions;

	private readonly ILogger<AgentService> _logger;

	private readonly SmartBindingService _smartBindingService;

	private readonly string _model;

	private readonly string? _systemPrompt;

	public AgentService(IToolRegistryFactory toolRegistryFactory, ISessionManager sessionManager, IOptions<AgentOptions> openAiOptions, ILogger<AgentService> logger, SmartBindingService smartBindingService, string model = "gpt-4o")
	{
		_toolRegistryFactory = toolRegistryFactory ?? throw new ArgumentNullException("toolRegistryFactory");
		_sessionManager = sessionManager ?? throw new ArgumentNullException("sessionManager");
		_openAiOptions = openAiOptions?.Value ?? throw new ArgumentNullException("openAiOptions");
		_logger = logger ?? throw new ArgumentNullException("logger");
		_smartBindingService = smartBindingService ?? throw new ArgumentNullException("smartBindingService");
		_model = model;
		_systemPrompt = LoadSystemPrompt();
	}

	private static string? LoadSystemPrompt()
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Prompts", "SystemPrompt.md");
		try
		{
			if (File.Exists(path))
			{
				return File.ReadAllText(path);
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private OpenAIClient CreateOpenAIClient(string? apiKey, string? conversationId = null)
	{
		if (string.IsNullOrEmpty(apiKey))
		{
			throw new InvalidOperationException("API key is required. Please provide API key in X-Cloud-Authorization header as 'Bearer <api-key>'");
		}
		OpenAIClientOptions openAIClientOptions = new OpenAIClientOptions();
		if (!string.IsNullOrEmpty(_openAiOptions.BaseUrl) && _openAiOptions.BaseUrl != "https://api.openai.com/v1")
		{
			openAIClientOptions.Endpoint = new Uri(_openAiOptions.BaseUrl);
		}
		openAIClientOptions.NetworkTimeout = TimeSpan.FromSeconds(_openAiOptions.TimeoutSeconds);
		openAIClientOptions.AddPolicy(new AddTypeHeaderPolicy(), PipelinePosition.PerCall);
		if (!string.IsNullOrEmpty(conversationId))
		{
			openAIClientOptions.AddPolicy(new AddConversationIdHeaderPolicy(conversationId), PipelinePosition.PerCall);
		}
		openAIClientOptions.AddPolicy(new OpenAIResponseLoggingPolicy(_logger), PipelinePosition.BeforeTransport);
		return new OpenAIClient(new ApiKeyCredential(apiKey), openAIClientOptions);
	}

	public async Task ValidateClientAsync(string? apiKey = null, string? conversationId = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		OpenAIClient openAIClient = CreateOpenAIClient(apiKey, conversationId);
		List<ChatMessage> messages = new List<ChatMessage>
		{
			ChatMessage.CreateSystemMessage("test"),
			ChatMessage.CreateUserMessage("Hi")
		};
		ChatCompletionOptions options = new ChatCompletionOptions
		{
			MaxOutputTokenCount = 1
		};
		try
		{
			await openAIClient.GetChatClient(_model).CompleteChatAsync(messages, options, cancellationToken);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to validate OpenAI client");
			throw;
		}
	}

	public async IAsyncEnumerable<AgentResponse> ResponsesAsync(AgentRequest request, string? apiKey = null, string? conversationId = null, [EnumeratorCancellation] CancellationToken cancellationToken = default(CancellationToken))
	{
		OpenAIClient openAiClient = CreateOpenAIClient(apiKey, conversationId);
		string sessionId = request.SessionId;
		ConversationSession session = await _sessionManager.GetSessionAsync(sessionId);
		if (session == null)
		{
			session = await _sessionManager.CreateSessionAsync();
			sessionId = session.SessionId;
		}
		bool isSmartBindingMode = false;
		string smartBindingPrompt = null;
		if (request.Parameters != null && request.Parameters.TryGetValue("refVariables", out object value))
		{
			try
			{
				List<string> refTunnels = ParseRefVariableTunnels(value);
				if (refTunnels != null && refTunnels.Count > 0 && session.SessionMetadata != null && session.SessionMetadata.TryGetValue("viewId", out object value2))
				{
					object obj = value2;
					long num2;
					if (obj is long num)
					{
						num2 = num;
					}
					else
					{
						num2 = ((!(obj is string s) || !long.TryParse(s, out var result)) ? 0 : result);
					}
					long num3 = num2;
					if (num3 > 0)
					{
						smartBindingPrompt = await _smartBindingService.BuildSmartBindingPromptAsync(refTunnels, num3, cancellationToken);
						isSmartBindingMode = true;
						_logger.LogInformation("进入智能绑定模式，变量引用: {RefTunnels}", string.Join(", ", refTunnels));
					}
				}
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "构建智能绑定提示词失败");
			}
		}
		List<ChatMessage> messages = (isSmartBindingMode ? new List<ChatMessage>() : session.Messages.ToList());
		IToolRegistry toolRegistry = (isSmartBindingMode ? _toolRegistryFactory.CreateSmartBindingRegistry() : _toolRegistryFactory.CreateCmsRegistry());
		if (messages.Count == 0)
		{
			string text = (isSmartBindingMode ? smartBindingPrompt : _systemPrompt);
			if (!string.IsNullOrEmpty(text))
			{
				SystemChatMessage item = ChatMessage.CreateSystemMessage(text);
				messages.Add(item);
			}
		}
		ChatCompletionOptions chatOptions = new ChatCompletionOptions
		{
			MaxOutputTokenCount = _openAiOptions.MaxOutputTokens
		};
		ChatMessage chatMessage;
		if (request.Images != null && request.Images.Count > 0)
		{
			List<ChatMessageContentPart> list = new List<ChatMessageContentPart> { ChatMessageContentPart.CreateTextPart(request.Message) };
			foreach (MessageImage image in request.Images)
			{
				ChatMessageContentPart item2 = ChatMessageContentPart.CreateImagePart(BinaryData.FromBytes(Convert.FromBase64String(image.Base64Data)), image.MimeType);
				list.Add(item2);
			}
			chatMessage = ChatMessage.CreateUserMessage(list);
		}
		else
		{
			chatMessage = ChatMessage.CreateUserMessage(request.Message);
		}
		messages.Add(chatMessage);
		await _sessionManager.AddMessageAsync(sessionId, chatMessage);
		yield return new AgentResponse
		{
			ActionType = AgentActionType.Started,
			Message = "开始处理您的请求...",
			SessionId = sessionId,
			IsCompleted = false
		};
		int num4 = -1;
		IEnumerator<ToolDefinition> enumerator2 = toolRegistry.GetAllToolDefinitions().GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				ToolDefinition current2 = enumerator2.Current;
				chatOptions.Tools.Add(CreateChatTool(current2));
			}
		}
		finally
		{
			if (num4 == -1)
			{
				enumerator2?.Dispose();
			}
		}
		List<FunctionCall> allFunctionCalls = new List<FunctionCall>();
		string errorMessage = "已达到最大处理轮数限制";
		for (int iteration = 0; iteration < 100; iteration++)
		{
			yield return new AgentResponse
			{
				ActionType = AgentActionType.Thinking,
				Message = "正在分析和思考...",
				SessionId = sessionId,
				IsCompleted = false
			};
			ClientResult<ChatCompletion> response;
			try
			{
				response = await openAiClient.GetChatClient(_model).CompleteChatAsync(messages, chatOptions, cancellationToken);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Request api failed");
				errorMessage = ex.Message;
				break;
			}
			if (response.Value.Content.Any())
			{
				string message = string.Join(Environment.NewLine, from c in response.Value.Content
					where c.Kind == ChatMessageContentPartKind.Text
					select c.Text);
				yield return new AgentResponse
				{
					ActionType = AgentActionType.GeneratingResponse,
					Message = message,
					SessionId = sessionId,
					IsCompleted = false,
					CompletedFunctionCalls = allFunctionCalls
				};
			}
			AssistantChatMessage assistantChatMessage = ChatMessage.CreateAssistantMessage(response.Value);
			messages.Add(assistantChatMessage);
			await _sessionManager.AddMessageAsync(sessionId, assistantChatMessage);
			if (response.Value.ToolCalls.Count == 0)
			{
				AgentActionButton[] actionBtns = null;
				if (isSmartBindingMode)
				{
					actionBtns = await GetSmartBindingActionButtonsAsync(sessionId);
					if (actionBtns != null && actionBtns.Length != 0)
					{
						await _sessionManager.AddActionRecordAsync(sessionId, actionBtns);
					}
				}
				yield return new AgentResponse
				{
					ActionType = AgentActionType.Completed,
					Message = "",
					SessionId = sessionId,
					IsCompleted = true,
					CompletedFunctionCalls = allFunctionCalls,
					ActionBtns = actionBtns
				};
				yield break;
			}
			foreach (ChatToolCall toolCall in response.Value.ToolCalls.Where((ChatToolCall call) => call.Kind == ChatToolCallKind.Function))
			{
				string name = toolCall.FunctionName;
				Dictionary<string, object> arguments = ParseArguments(toolCall.FunctionArguments);
				yield return new AgentResponse
				{
					ActionType = AgentActionType.CallingFunction,
					Message = "正在执行 " + name + " ...",
					SessionId = sessionId,
					FunctionName = name,
					FunctionArguments = arguments,
					IsCompleted = false
				};
				FunctionCall item3 = new FunctionCall
				{
					Name = name,
					Arguments = arguments,
					CallId = toolCall.Id
				};
				allFunctionCalls.Add(item3);
				if (toolRegistry.GetToolDefinition(name) == null)
				{
					ToolChatMessage toolChatMessage = ChatMessage.CreateToolMessage(toolCall.Id, JsonSerializer.Serialize(new
					{
						error = "Tool '" + name + "' not found"
					}));
					messages.Add(toolChatMessage);
					await _sessionManager.AddMessageAsync(sessionId, toolChatMessage);
					continue;
				}
				AgentResponse agentResponse;
				ToolChatMessage toolMessage;
				try
				{
					object obj2 = await toolRegistry.ExecuteToolAsync(name, arguments, sessionId, cancellationToken);
					agentResponse = new AgentResponse
					{
						ActionType = AgentActionType.FunctionCompleted,
						Message = name + " 执行完成",
						SessionId = sessionId,
						FunctionName = name,
						FunctionResult = obj2,
						IsCompleted = false
					};
					toolMessage = ChatMessage.CreateToolMessage(toolCall.Id, JsonSerializer.Serialize(obj2));
				}
				catch (Exception ex2)
				{
					agentResponse = new AgentResponse
					{
						ActionType = AgentActionType.FunctionFailed,
						Message = name + " 执行失败: " + ex2.Message,
						SessionId = sessionId,
						FunctionName = name,
						Error = ex2.Message,
						IsCompleted = false
					};
					toolMessage = ChatMessage.CreateToolMessage(toolCall.Id, JsonSerializer.Serialize(new
					{
						error = ex2.Message
					}));
				}
				yield return agentResponse;
				messages.Add(toolMessage);
				await _sessionManager.AddMessageAsync(sessionId, toolMessage);
			}
		}
		yield return new AgentResponse
		{
			ActionType = AgentActionType.Error,
			SessionId = sessionId,
			Error = errorMessage,
			IsCompleted = true
		};
	}

	private static ChatTool CreateChatTool(ToolDefinition toolDef)
	{
		return ChatTool.CreateFunctionTool(toolDef.Name, toolDef.Description, BinaryData.FromObjectAsJson(toolDef.Parameters));
	}

	private static Dictionary<string, object>? ParseArguments(BinaryData? arguments)
	{
		if (arguments == null)
		{
			return null;
		}
		try
		{
			return arguments.ToObjectFromJson<Dictionary<string, object>>();
		}
		catch (Exception)
		{
			return new Dictionary<string, object>();
		}
	}

	/// <summary>
	/// 解析 refVariableTunnels 参数
	/// </summary>
	private static List<string>? ParseRefVariableTunnels(object refTunnelsObj)
	{
		try
		{
			if (refTunnelsObj is JsonElement jsonElement)
			{
				if (jsonElement.ValueKind == JsonValueKind.Array)
				{
					List<string> list = new List<string>();
					foreach (JsonElement item2 in jsonElement.EnumerateArray())
					{
						string text = item2.GetString();
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
					return (list.Count > 0) ? list : null;
				}
			}
			else
			{
				if (refTunnelsObj is string item)
				{
					return new List<string> { item };
				}
				if (refTunnelsObj is List<string> result)
				{
					return result;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	/// <summary>
	/// 获取智能绑定建议的 ActionButton
	/// </summary>
	private async Task<AgentActionButton[]?> GetSmartBindingActionButtonsAsync(string sessionId)
	{
		try
		{
			ConversationSession conversationSession = await _sessionManager.GetSessionAsync(sessionId);
			if (conversationSession?.SessionMetadata == null)
			{
				return null;
			}
			if (!conversationSession.SessionMetadata.TryGetValue("smartBindingSuggestions", out object value))
			{
				return null;
			}
			AgentVariableSuggestion[] array = null;
			if (value is JsonElement element)
			{
				array = element.Deserialize<AgentVariableSuggestion[]>();
			}
			else if (value is List<AgentVariableSuggestion> list)
			{
				array = list.ToArray();
			}
			if (array == null || array.Length == 0)
			{
				return null;
			}
			return new AgentActionButton[1] { AgentActionButton.GetSuggestionsActionButton(array) };
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "获取智能绑定建议失败");
			return null;
		}
	}
}
