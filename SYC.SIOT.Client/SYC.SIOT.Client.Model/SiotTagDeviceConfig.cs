using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SYC.SIOT.Client.Model;

public class SiotTagDeviceConfig
{
	[JsonProperty("pId")]
	public Guid Id { get; set; }

	[JsonProperty("pName")]
	public string Name { get; set; }

	[JsonProperty("proName")]
	public string ProtocolName { get; set; }

	[JsonProperty("pModel")]
	public string Model { get; set; }

	[JsonProperty("pSupplier")]
	public string Supplier { get; set; }

	[JsonProperty("heartBeatEnable")]
	public int HeartBeatEnable { get; set; }

	[JsonProperty("heartBeatPeriod")]
	public int HeartBeatPeriod { get; set; }

	[JsonProperty("heartBeatVariable")]
	public string HeartBeatVariable { get; set; }

	[JsonProperty("params")]
	public JObject Params { get; set; }

	[JsonProperty("variables")]
	public List<SiotTagConfig> Variables { get; set; }
}
