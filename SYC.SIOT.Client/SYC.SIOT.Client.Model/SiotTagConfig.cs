using System;
using Newtonsoft.Json;

namespace SYC.SIOT.Client.Model;

public class SiotTagConfig
{
	[JsonProperty("vId")]
	public Guid Id { get; set; }

	[JsonProperty("vName")]
	public string Name { get; set; }

	[JsonProperty("vDesc")]
	public string Desc { get; set; }

	[JsonProperty("vDataType")]
	public string DataType { get; set; }

	[JsonProperty("vAddress")]
	public string Address { get; set; }

	[JsonProperty("vStringLength")]
	public string StringLength { get; set; }

	[JsonProperty("vZoom")]
	public string Zoom { get; set; }

	[JsonProperty("vDigit")]
	public string Digit { get; set; }

	[JsonProperty("vRule")]
	public int Rule { get; set; }

	[JsonProperty("vArrayId")]
	public Guid ArrayId { get; set; }

	[JsonProperty("vArrayName")]
	public string ArrayName { get; set; }

	[JsonProperty("pId")]
	public Guid DeviceId { get; set; }

	[JsonProperty("vAddTime")]
	public long AddTime { get; set; }

	[JsonProperty("isUseRoundInterval")]
	public bool IsUseRoundInterval { get; set; }

	[JsonProperty("pSite")]
	public string Site { get; set; }

	[JsonProperty("vInterval")]
	public int Interval { get; set; }

	[JsonProperty("vMode")]
	public int Mode { get; set; }

	[JsonProperty("vCollectPeriod")]
	public int CollectPeriod { get; set; }
}
