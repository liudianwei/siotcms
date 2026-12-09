using System.Collections.Generic;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteTagsRequest
{
	[JsonProperty("tagDatas")]
	public IReadOnlyDictionary<string, string> TagDatas { get; set; }

	public WriteTagsRequest(IReadOnlyDictionary<string, string> tagDatas)
	{
		TagDatas = tagDatas;
	}
}
