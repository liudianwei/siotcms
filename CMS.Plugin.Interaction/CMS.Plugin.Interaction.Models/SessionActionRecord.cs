using System;

namespace CMS.Plugin.Interaction.Models;

/// <summary>
/// 会话中的 ActionButton 记录
/// </summary>
public record SessionActionRecord
{
	/// <summary>
	/// 触发该 ActionBtns 时的消息索引（在该消息之后显示）
	/// </summary>
	public int AfterMessageIndex { get; init; }

	/// <summary>
	/// ActionBtns 数据
	/// </summary>
	public AgentActionButton[] ActionBtns { get; init; } = Array.Empty<AgentActionButton>();

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
