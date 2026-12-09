using System.Text.Json.Serialization;
using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models.DTOs;

public class DongleLicenseData : ICheckable<DongleLicenseDataChecklist>
{
	[JsonPropertyName("bizId")]
	public string? BizId { get; set; }

	[JsonPropertyName("licenseCode")]
	public string? LicenseCode { get; set; }

	[JsonPropertyName("secretKey")]
	public string? SecretKey { get; set; }

	[JsonPropertyName("serialNumber")]
	public string? SerialNumber { get; set; }

	public (AuthorizeResult, string?) Check(DongleLicenseDataChecklist checklist)
	{
		if (!checklist.securityDongle.Equals(SecretKey))
		{
			return (AuthorizeResult.Error, "Serial number of dongle doesn't match");
		}
		return (AuthorizeResult.Success, string.Empty);
	}
}
