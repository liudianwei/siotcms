using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;
using OpenAI.Chat;

namespace CMS.Plugin.Interaction.Interfaces;

public interface ISessionManager
{
	Task<ConversationSession> CreateSessionAsync(Dictionary<string, object>? metadata = null);

	Task<ConversationSession?> GetSessionAsync(string sessionId);

	Task<List<SessionSummary>> GetSessionsAsync(int limit = 50);

	Task<ConversationSession> UpdateSessionAsync(ConversationSession session);

	Task<bool> DeleteSessionAsync(string sessionId);

	Task<ConversationSession> AddMessageAsync(string sessionId, ChatMessage message);

	Task<List<ChatMessage>> GetSessionMessagesAsync(string sessionId, int limit = 100);

	Task<bool> ClearSessionAsync(string sessionId);

	Task<int> CleanupExpiredSessionsAsync(TimeSpan expireAfter);

	/// <summary>
	/// 添加 ActionRecord 到会话
	/// </summary>
	Task<ConversationSession> AddActionRecordAsync(string sessionId, AgentActionButton[] actionBtns);
}
