using System.Text.Json.Serialization;
using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models.DTOs;

public class SecretKeyLicenseData : ICheckable<SecretKeyLicenseDataChecklist>
{
	[JsonPropertyName("bizId")]
	public string? BizId { get; set; }

	[JsonPropertyName("licenseCode")]
	public string? LicenseCode { get; set; }

	[JsonPropertyName("secretKey")]
	public string? SecretKey { get; set; }

	[JsonPropertyName("serialNumber")]
	public string? SerialNumber { get; set; }

	public (AuthorizeResult, string?) Check(SecretKeyLicenseDataChecklist checklist)
	{
		if (!checklist.secretKey.Equals(SecretKey))
		{
			return (AuthorizeResult.Error, "Secret key doesn't match");
		}
		if (!checklist.serialNumber.Equals(SerialNumber))
		{
			return (AuthorizeResult.SecretKeyOccupied, "Secret key already in use");
		}
		return (AuthorizeResult.Success, null);
	}
}
