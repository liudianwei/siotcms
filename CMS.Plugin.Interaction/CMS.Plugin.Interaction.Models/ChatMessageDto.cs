namespace CMS.Plugin.Interaction.Models;

public record ChatMessageDto
{
	/// <summary>
	/// 消息类型
	/// </summary>
	public ChatMessageType Type { get; init; }

	/// <summary>
	/// 角色：user / assistant
	/// </summary>
	public string? Role { get; init; }

	/// <summary>
	/// 当 Type = Text 时有值
	/// </summary>
	public string? Content { get; init; }

	/// <summary>
	/// 当 Type = ActionButtons 时有值
	/// </summary>
	public AgentActionButton[]? ActionBtns { get; init; }
}
