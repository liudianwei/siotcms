using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public class AgentRequest
{
	public string? Message { get; set; }

	public string? SessionId { get; set; }

	public Dictionary<string, object>? Parameters { get; set; }

	public List<MessageImage>? Images { get; set; }
}
