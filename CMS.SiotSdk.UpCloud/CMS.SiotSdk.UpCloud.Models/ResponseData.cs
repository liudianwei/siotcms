using Newtonsoft.Json;

namespace CMS.SiotSdk.UpCloud.Models;

public class ResponseData
{
	[JsonProperty("data")]
	public string Data { get; set; }

	[JsonProperty("quality")]
	public int Quality { get; set; }
}
