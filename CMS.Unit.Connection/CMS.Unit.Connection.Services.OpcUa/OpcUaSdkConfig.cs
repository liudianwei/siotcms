using System.Collections.Generic;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using Newtonsoft.Json;

namespace CMS.Unit.Connection.Services.OpcUa;

public class OpcUaSdkConfig : OpcUaConfigDto
{
	public string ServerName { get; set; } = "opc.tcp://127.0.0.1:6900";

	public int Port { get; set; }

	public bool IsEnable { get; set; } = true;

	public new bool None { get; set; }

	public new bool Basic128Rsa15 { get; set; }

	public new string Basic128Rsa15Mode { get; set; }

	public new bool Basic256 { get; set; }

	public new string Basic256Mode { get; set; }

	public new bool Basic256Sha256 { get; set; }

	public new string Basic256Sha256Mode { get; set; }

	public new bool AnonymousIsEnable { get; set; }

	[JsonProperty("users")]
	public List<OpcUaUser> Users { get; set; } = new List<OpcUaUser>();
}
