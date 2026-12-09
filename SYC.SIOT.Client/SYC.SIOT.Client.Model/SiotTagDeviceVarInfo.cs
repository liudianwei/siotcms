using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagDeviceVarInfo
{
	[JsonProperty("tagName")]
	public string TagName { get; set; }

	[JsonProperty("tagType")]
	public string TagType { get; set; }

	[JsonProperty("tagAddress")]
	public string TagAddress { get; set; }

	[JsonProperty("tagStrLen")]
	public int? TagStrLen { get; set; }

	[JsonProperty("vName")]
	public string VarName { get; set; }
}
