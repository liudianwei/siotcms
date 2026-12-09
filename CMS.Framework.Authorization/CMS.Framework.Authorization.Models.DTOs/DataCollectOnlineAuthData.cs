using System.Text.Json.Serialization;

namespace CMS.Framework.Authorization.Models.DTOs;

public class DataCollectOnlineAuthData
{
	[JsonPropertyName("bizId")]
	public string? BizId { get; set; }

	[JsonPropertyName("licenseCode")]
	public string? LicenseCode { get; set; }

	[JsonPropertyName("serialNumber")]
	public string? SerialNumber { get; set; }
}
