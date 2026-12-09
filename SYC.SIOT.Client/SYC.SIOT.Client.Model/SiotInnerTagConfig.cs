using System;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotInnerTagConfig
{
	[JsonProperty("vId")]
	public Guid Id { get; set; }

	[JsonProperty("vName")]
	public string Name { get; set; }

	[JsonProperty("vDesc")]
	public string Desc { get; set; }

	[JsonProperty("vDataType")]
	public string DataType { get; set; }

	[JsonProperty("vMax")]
	public string Max { get; set; }

	[JsonProperty("vMin")]
	public string Min { get; set; }

	[JsonProperty("vInitType")]
	public string InitType { get; set; }

	[JsonProperty("vArrayId")]
	public Guid ArrayId { get; set; }

	[JsonProperty("vArrayName")]
	public string ArrayName { get; set; }

	[JsonProperty("vSettingValue")]
	public string SettingValue { get; set; }

	[JsonProperty("vAddTime")]
	public long AddTime { get; set; }
}
