using System.Collections.Generic;
using Newtonsoft.Json;
using SYC.SIOT.Client.Model;

namespace SYC.SIOT.Client.Http.Dtos;

public class WriteTagsResponse : CodeResponse<SiotReadWriteCodeResult>
{
	[JsonProperty("tagResults")]
	public IReadOnlyDictionary<string, SiotTagDataQuality> TagResults { get; set; }
}
