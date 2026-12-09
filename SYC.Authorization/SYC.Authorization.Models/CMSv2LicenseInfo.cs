using System;
using System.Collections.Generic;

namespace SYC.Authorization.Models;

public class CMSv2LicenseInfo : LicenseInfo
{
	public OSTypes SystemLimit { get; set; }

	public ulong? ClientLimit { get; set; }

	public ulong? TagLimit { get; set; }

	public ulong? TunnelLimit { get; set; }

	public string[] Protocols { get; set; } = Array.Empty<string>();

	public string[] Components { get; set; } = Array.Empty<string>();

	public string[] Services { get; set; } = Array.Empty<string>();

	public Dictionary<string, string> ExtendedAttributes { get; set; } = new Dictionary<string, string>();

	public CMSv2LicenseInfo()
	{
	}

	public CMSv2LicenseInfo(CMSv1LicenseInfo licenseInfo)
	{
		SerialNumber = licenseInfo.SerialNumber;
		Manufacturer = licenseInfo.Manufacturer;
		IsPermanent = licenseInfo.IsPermanent;
		ExpiredTime = licenseInfo.ExpiredTime;
		SystemLimit = OSTypes.All;
		ClientLimit = 2uL;
		TagLimit = ((licenseInfo.PointAuth == null) ? ((ulong?)null) : new ulong?(ulong.Parse(licenseInfo.PointAuth)));
		TunnelLimit = ((licenseInfo.DeviceAuth == null) ? ((ulong?)null) : new ulong?(ulong.Parse(licenseInfo.DeviceAuth)));
		Protocols = new string[14]
		{
			"AB_Micro_TCP", "Beckhoff_ADS_Addr", "Beckhoff_ADS_Tag", "EtherNet/IP_CIP", "Fins_TCP", "HostLink", "KV_HostLinkEth", "MC3E_Binary_Ethernet", "MCA1E_Binary_Ethernet", "Modbus_RTU",
			"Modbus_TCP", "OPC_DA", "OPC_UA", "S7_TCP"
		};
		Services = new string[7] { "var", "data", "alarm", "connection", "upcloud", "trend", "historicarchive" };
		Components = new string[3] { "PermissionManage", "ChartLineTrendConfig", "LogManage" };
	}
}
