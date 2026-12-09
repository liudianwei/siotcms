using System.Text.Json.Serialization;

namespace CMS.Framework.Authorization.Models.DTOs;

public class DataCollectInfoData
{
	[JsonPropertyName("dataCollectId")]
	public string? DataCollectId { get; set; }

	[JsonPropertyName("tenantId")]
	public string? TenantId { get; set; }

	[JsonPropertyName("iotdaHost")]
	public string? IotdaHost { get; set; }

	[JsonPropertyName("iotdaPort")]
	public string? IotdaPort { get; set; }

	[JsonPropertyName("mqttClientId")]
	public string? MqttClientId { get; set; }

	[JsonPropertyName("iotDeviceId")]
	public string? IotDeviceId { get; set; }

	[JsonPropertyName("secKey")]
	public string? SecKey { get; set; }

	[JsonPropertyName("oriSecKey")]
	public string? OriSecKey { get; set; }
}
