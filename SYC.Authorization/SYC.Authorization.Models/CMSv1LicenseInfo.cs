namespace SYC.Authorization.Models;

public class CMSv1LicenseInfo : LicenseInfo
{
	public ulong ModuleAuth { get; set; }

	public string PointAuth { get; set; }

	public string DeviceAuth { get; set; }
}
