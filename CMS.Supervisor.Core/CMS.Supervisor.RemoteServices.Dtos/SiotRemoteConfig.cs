using System.Text.Json.Serialization;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class SiotRemoteConfig
{
	[JsonPropertyName("NodeId")]
	public string? NodeId { get; set; }

	[JsonPropertyName("NodeName")]
	public string? NodeName { get; set; }

	[JsonPropertyName("Server")]
	public string? Server { get; set; }

	[JsonPropertyName("VerifyCode")]
	public string? VerifyCode { get; set; }

	[JsonPropertyName("UseEncry")]
	public bool UseEncry { get; set; }

	[JsonPropertyName("UseCompress")]
	public bool UseCompress { get; set; }

	[JsonPropertyName("IsEnabled")]
	public bool IsEnabled { get; set; }

	[JsonPropertyName("NetworkCard")]
	public string? NetworkCard { get; set; }

	public SiotRemoteConfig()
	{
	}

	public SiotRemoteConfig(RemoteStartOptions config)
	{
		IsEnabled = true;
		NodeName = "CMS";
		NodeId = config.Sn;
		VerifyCode = config.VerifCode;
		NetworkCard = config.Adapter;
		Server = config.Server;
		UseCompress = config.UseCompress;
		UseEncry = config.UseEncry;
	}
}
