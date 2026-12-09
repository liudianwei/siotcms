using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace CMS.Plugin.Interaction.Services;

public class InMemorySessionManager : ISessionManager
{
	private readonly ConcurrentDictionary<string, ConversationSession> _sessions = new ConcurrentDictionary<string, ConversationSession>();

	private readonly ILogger<InMemorySessionManager> _logger;

	public InMemorySessionManager(ILogger<InMemorySessionManager> logger)
	{
		_logger = logger;
	}

	public Task<ConversationSession> CreateSessionAsync(Dictionary<string, object>? metadata = null)
	{
		string text = Guid.NewGuid().ToString();
		ConversationSession conversationSession = new ConversationSession
		{
			SessionId = text,
			SessionMetadata = metadata
		};
		_sessions.TryAdd(text, conversationSession);
		_logger.LogInformation("Created new session {SessionId}", text);
		return Task.FromResult(conversationSession);
	}

	public Task<ConversationSession?> GetSessionAsync(string sessionId)
	{
		_sessions.TryGetValue(sessionId, out ConversationSession value);
		if (value != null)
		{
			ConversationSession conversationSession = value with
			{
				LastAccessedAt = DateTime.UtcNow
			};
			_sessions.TryUpdate(sessionId, conversationSession, value);
			return Task.FromResult(conversationSession);
		}
		return Task.FromResult<ConversationSession>(null);
	}

	public Task<List<SessionSummary>> GetSessionsAsync(int limit = 50)
	{
		return Task.FromResult((from s in (from s in _sessions.Values
				where s.IsActive
				orderby s.LastAccessedAt descending
				select s).Take(limit)
			select new SessionSummary
			{
				SessionId = s.SessionId,
				CreatedAt = s.CreatedAt,
				LastAccessedAt = s.LastAccessedAt,
				MessageCount = s.Messages.Count,
				LastMessage = GetLastMessageContent(s.Messages.LastOrDefault()),
				IsActive = s.IsActive
			}).ToList());
	}

	public Task<ConversationSession> UpdateSessionAsync(ConversationSession session)
	{
		ConversationSession updatedSession = session with
		{
			LastAccessedAt = DateTime.UtcNow
		};
		_sessions.AddOrUpdate(session.SessionId, updatedSession, (string _, ConversationSession _) => updatedSession);
		return Task.FromResult(updatedSession);
	}

	public Task<bool> DeleteSessionAsync(string sessionId)
	{
		bool flag = _sessions.TryRemove(sessionId, out ConversationSession _);
		if (flag)
		{
			_logger.LogInformation("Deleted session {SessionId}", sessionId);
		}
		return Task.FromResult(flag);
	}

	public async Task<ConversationSession> AddMessageAsync(string sessionId, ChatMessage message)
	{
		ConversationSession conversationSession = await GetSessionAsync(sessionId);
		if (conversationSession == null)
		{
			throw new InvalidOperationException("Session " + sessionId + " not found");
		}
		List<ChatMessage> messages = new List<ChatMessage>(conversationSession.Messages) { message };
		ConversationSession conversationSession2 = conversationSession with
		{
			Messages = messages,
			LastAccessedAt = DateTime.UtcNow
		};
		_sessions.TryUpdate(sessionId, conversationSession2, conversationSession);
		return conversationSession2;
	}

	public async Task<List<ChatMessage>> GetSessionMessagesAsync(string sessionId, int limit = 100)
	{
		ConversationSession conversationSession = await GetSessionAsync(sessionId);
		if (conversationSession == null)
		{
			return new List<ChatMessage>();
		}
		return conversationSession.Messages.TakeLast(limit).ToList();
	}

	public async Task<bool> ClearSessionAsync(string sessionId)
	{
		ConversationSession conversationSession = await GetSessionAsync(sessionId);
		if (conversationSession == null)
		{
			return false;
		}
		ConversationSession newValue = conversationSession with
		{
			Messages = new List<ChatMessage>(),
			LastAccessedAt = DateTime.UtcNow
		};
		_sessions.TryUpdate(sessionId, newValue, conversationSession);
		_logger.LogInformation("Cleared messages for session {SessionId}", sessionId);
		return true;
	}

	public Task<int> CleanupExpiredSessionsAsync(TimeSpan expireAfter)
	{
		DateTime expiredTime = DateTime.UtcNow - expireAfter;
		List<string?> list = (from s in _sessions.Values
			where s.LastAccessedAt < expiredTime
			select s.SessionId).ToList();
		int num = 0;
		foreach (string item in list)
		{
			if (_sessions.TryRemove(item, out ConversationSession _))
			{
				num++;
			}
		}
		if (num > 0)
		{
			_logger.LogInformation("Cleaned up {Count} expired sessions", num);
		}
		return Task.FromResult(num);
	}

	public async Task<ConversationSession> AddActionRecordAsync(string sessionId, AgentActionButton[] actionBtns)
	{
		ConversationSession conversationSession = await GetSessionAsync(sessionId);
		if (conversationSession == null)
		{
			throw new InvalidOperationException("Session " + sessionId + " not found");
		}
		SessionActionRecord sessionActionRecord = new SessionActionRecord
		{
			AfterMessageIndex = conversationSession.Messages.Count - 1,
			ActionBtns = actionBtns
		};
		List<SessionActionRecord> actionRecords = new List<SessionActionRecord>(conversationSession.ActionRecords) { sessionActionRecord };
		ConversationSession conversationSession2 = conversationSession with
		{
			ActionRecords = actionRecords,
			LastAccessedAt = DateTime.UtcNow
		};
		_sessions.TryUpdate(sessionId, conversationSession2, conversationSession);
		_logger.LogInformation("Added action record to session {SessionId}, after message index {Index}", sessionId, sessionActionRecord.AfterMessageIndex);
		return conversationSession2;
	}

	private static string? GetLastMessageContent(ChatMessage? message)
	{
		if (message == null)
		{
			return null;
		}
		ChatMessageContent content = message.Content;
		if (content != null && content.Count > 0)
		{
			return (from c in message.Content
				where c.Kind == ChatMessageContentPartKind.Text
				select c.Text).FirstOrDefault();
		}
		return null;
	}
}
