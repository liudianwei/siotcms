using System;

namespace SYC.Authorization.Models;

public class LicenseInfo
{
	public string SerialNumber { get; set; }

	public string Manufacturer { get; set; }

	public bool IsPermanent { get; set; }

	public DateTime ExpiredTime { get; set; }
}
