using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class ReadTagsResponse : CodeResponse<SiotReadWriteCodeResult>
{
	[JsonProperty("tagDatas")]
	public IReadOnlyDictionary<string, SiotTagValue> TagDatas { get; set; }
}
