using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class ReadTagsRequest
{
	[JsonProperty("tagNames")]
	public IReadOnlyList<string> TagNames { get; set; }

	[JsonProperty("sessionid")]
	public string SessionId { get; set; }

	public ReadTagsRequest(IReadOnlyList<string> tagNames, string sessionId = null)
	{
		TagNames = tagNames;
		SessionId = sessionId;
	}
}
