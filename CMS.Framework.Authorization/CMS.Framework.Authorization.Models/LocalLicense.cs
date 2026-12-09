using CMS.Framework.Authorization.Enums;

namespace CMS.Framework.Authorization.Models;

public class LocalLicense
{
	public AuthorizationType AuthorizationType { get; set; }

	public string? SecretKey { get; set; }

	public FileLicenseVersion FileLicenseVersion { get; set; } = FileLicenseVersion.V2;

	public string? LicenseContent { get; set; }

	public string? DongleSn { get; set; }
}
