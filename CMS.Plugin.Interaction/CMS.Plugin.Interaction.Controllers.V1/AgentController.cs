using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Models;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace CMS.Plugin.Interaction.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/interaction/agent")]
[ApiVersion("1.0")]
public class AgentController : ControllerBase
{
	private readonly IAgent _agent;

	private readonly ISessionManager _sessionManager;

	private readonly ILogger<AgentController> _logger;

	private static readonly Dictionary<string, string> _sessionCache = new Dictionary<string, string>();

	public AgentController(IAgent agent, ISessionManager sessionManager, ILogger<AgentController> logger)
	{
		_agent = agent;
		_sessionManager = sessionManager;
		_logger = logger;
	}

	[HttpPost("stream")]
	public async Task<IActionResult> ProcessStreamAsync([FromBody] AgentRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(request.SessionId))
		{
			return StatusCode(400, new
			{
				error = "SessionId is empty"
			});
		}
		_logger.LogInformation("Processing streaming agent request: {Message}", request.Message);
		string apiKey = null;
		if (Request.Headers.TryGetValue("X-Cloud-Authorization", out var value))
		{
			string text = value.FirstOrDefault();
			if (!string.IsNullOrEmpty(text) && text.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
			{
				apiKey = text.Substring("Bearer ".Length).Trim();
			}
		}
		if (request.Images != null && request.Images.Count > 0)
		{
			foreach (MessageImage image in request.Images)
			{
				_logger.LogInformation("Image: {FileName}, {MimeType}, Base64Length: {Length}", image.FileName, image.MimeType, image.Base64Data?.Length ?? 0);
			}
		}
		string conversationId = Guid.NewGuid().ToString();
		_logger.LogInformation("Generated conversation-id: {ConversationId}", conversationId);
		try
		{
			await _agent.ValidateClientAsync(apiKey, conversationId, cancellationToken);
		}
		catch (InvalidOperationException ex)
		{
			_logger.LogWarning(ex, "Invalid API configuration");
			return BadRequest(new BaseErrorInfo
			{
				Code = 400,
				Msg = ex.Message
			});
		}
		catch (ClientResultException ex2)
		{
			_logger.LogWarning(ex2, "Client validation failed with status {StatusCode}", ex2.Status);
			return StatusCode(ex2.Status, new BaseErrorInfo
			{
				Code = ex2.Status,
				Msg = ex2.Message
			});
		}
		catch (Exception ex3)
		{
			_logger.LogError(ex3, "Failed to validate client");
			return StatusCode(500, new BaseErrorInfo
			{
				Code = 500,
				Msg = ex3.Message
			});
		}
		return new PushStreamResult<AgentResponse>(_agent.ResponsesAsync(request, apiKey, conversationId, cancellationToken), "text/event-stream", cancellationToken);
	}

	[HttpGet("health")]
	public IActionResult Health()
	{
		return Ok(new
		{
			status = "healthy",
			timestamp = DateTime.UtcNow
		});
	}

	[HttpPost("sessions")]
	public async Task<ActionResult<ConversationSession>> CreateSessionAsync([FromBody] CreateSessionRequest request)
	{
		_ = 2;
		try
		{
			ConversationSession conversationSession;
			if (!string.IsNullOrWhiteSpace(request.SessionKey))
			{
				if (_sessionCache.TryGetValue(request.SessionKey, out string value))
				{
					conversationSession = await _sessionManager.GetSessionAsync(value);
				}
				else
				{
					Dictionary<string, object> dictionary = request.Metadata ?? new Dictionary<string, object>();
					dictionary["viewId"] = request.SessionKey;
					conversationSession = await _sessionManager.CreateSessionAsync(dictionary);
					_sessionCache[request.SessionKey] = conversationSession.SessionId;
				}
			}
			else
			{
				conversationSession = await _sessionManager.CreateSessionAsync(request.Metadata);
			}
			if (conversationSession == null)
			{
				throw new ArgumentNullException("session");
			}
			ConversationSessionDto value2 = new ConversationSessionDto
			{
				SessionId = conversationSession.SessionId,
				SessionMetadata = conversationSession.SessionMetadata,
				LastAccessedAt = conversationSession.LastAccessedAt,
				CreatedAt = conversationSession.CreatedAt,
				IsActive = conversationSession.IsActive,
				Messages = GetChatMessageDto(conversationSession.Messages.ToList())
			};
			return Ok(value2);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to create session");
			return StatusCode(500, new
			{
				error = "Failed to create session"
			});
		}
	}

	[HttpGet("sessions/{sessionId}")]
	public async Task<ActionResult<ConversationSessionDto>> GetSessionAsync(string sessionId)
	{
		try
		{
			ConversationSession conversationSession = await _sessionManager.GetSessionAsync(sessionId);
			if (conversationSession == null)
			{
				return NotFound(new
				{
					error = "Session not found"
				});
			}
			ConversationSessionDto value = new ConversationSessionDto
			{
				SessionId = conversationSession.SessionId,
				SessionMetadata = conversationSession.SessionMetadata,
				LastAccessedAt = conversationSession.LastAccessedAt,
				CreatedAt = conversationSession.CreatedAt,
				IsActive = conversationSession.IsActive,
				Messages = GetChatMessageDtoWithActionBtns(conversationSession)
			};
			return Ok(value);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to get session {SessionId}", sessionId);
			return StatusCode(500, new
			{
				error = "Failed to get session"
			});
		}
	}

	[HttpGet("sessions")]
	public async Task<ActionResult<List<SessionSummary>>> GetSessionsAsync([FromQuery] int limit = 50)
	{
		try
		{
			return Ok(await _sessionManager.GetSessionsAsync(limit));
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to get sessions");
			return StatusCode(500, new
			{
				error = "Failed to get sessions"
			});
		}
	}

	[HttpGet("sessions/{sessionId}/messages")]
	public async Task<ActionResult<List<ChatMessageDto>>> GetSessionMessagesAsync(string sessionId, [FromQuery] int limit = 100)
	{
		try
		{
			return Ok(GetChatMessageDto(await _sessionManager.GetSessionMessagesAsync(sessionId, limit)));
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to get messages for session {SessionId}", sessionId);
			return StatusCode(500, new
			{
				error = "Failed to get session messages"
			});
		}
	}

	[HttpDelete("sessions/{sessionId}")]
	public async Task<IActionResult> DeleteSessionAsync(string sessionId)
	{
		try
		{
			if (!(await _sessionManager.DeleteSessionAsync(sessionId)))
			{
				return NotFound(new
				{
					error = "Session not found"
				});
			}
			return Ok(new
			{
				message = "Session deleted successfully"
			});
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to delete session {SessionId}", sessionId);
			return StatusCode(500, new
			{
				error = "Failed to delete session"
			});
		}
	}

	[HttpPost("sessions/{sessionId}/clear")]
	public async Task<IActionResult> ClearSessionAsync(string sessionId)
	{
		try
		{
			if (!(await _sessionManager.ClearSessionAsync(sessionId)))
			{
				return NotFound(new
				{
					error = "Session not found"
				});
			}
			return Ok(new
			{
				message = "Session cleared successfully"
			});
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Failed to clear session {SessionId}", sessionId);
			return StatusCode(500, new
			{
				error = "Failed to clear session"
			});
		}
	}

	private static List<ChatMessageDto> GetChatMessageDto(List<ChatMessage>? messages)
	{
		List<ChatMessageDto> list = new List<ChatMessageDto>();
		if (messages == null || messages.Count == 0)
		{
			return list;
		}
		foreach (ChatMessage message in messages)
		{
			if (message.Content.Count <= 0)
			{
				continue;
			}
			string text;
			if (message is UserChatMessage)
			{
				text = "user";
			}
			else
			{
				text = ((!(message is AssistantChatMessage)) ? null : "assistant");
			}
			string text2 = text;
			if (text2 == null)
			{
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ChatMessageContentPart item in message.Content)
			{
				stringBuilder.AppendLine(item.Text);
			}
			list.Add(new ChatMessageDto
			{
				Role = text2,
				Content = stringBuilder.ToString()
			});
		}
		return list;
	}

	/// <summary>
	/// 获取带 ActionBtns 的消息列表（ActionBtns 作为独立项插入）
	/// </summary>
	private static List<ChatMessageDto> GetChatMessageDtoWithActionBtns(ConversationSession session)
	{
		List<ChatMessageDto> list = new List<ChatMessageDto>();
		if (session.Messages.Count == 0)
		{
			return list;
		}
		Dictionary<int, AgentActionButton[]> dictionary = (from r in session.ActionRecords
			group r by r.AfterMessageIndex).ToDictionary((IGrouping<int, SessionActionRecord> g) => g.Key, (IGrouping<int, SessionActionRecord> g) => g.SelectMany((SessionActionRecord r) => r.ActionBtns).ToArray());
		int num = 0;
		foreach (ChatMessage message in session.Messages)
		{
			if (message.Content.Count <= 0)
			{
				num++;
				continue;
			}
			string text;
			if (message is UserChatMessage)
			{
				text = "user";
			}
			else
			{
				text = ((!(message is AssistantChatMessage)) ? null : "assistant");
			}
			string text2 = text;
			if (text2 == null)
			{
				num++;
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ChatMessageContentPart item in message.Content)
			{
				stringBuilder.AppendLine(item.Text);
			}
			list.Add(new ChatMessageDto
			{
				Type = ChatMessageType.Text,
				Role = text2,
				Content = stringBuilder.ToString()
			});
			if (dictionary.TryGetValue(num, out var value) && value.Length != 0)
			{
				list.Add(new ChatMessageDto
				{
					Type = ChatMessageType.ActionButtons,
					Role = text2,
					ActionBtns = value
				});
			}
			num++;
		}
		return list;
	}
}
