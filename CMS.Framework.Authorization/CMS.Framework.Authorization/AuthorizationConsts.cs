using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using CMS.Framework.Authorization.Enums;
using CMS.Framework.Authorization.Models;

namespace CMS.Framework.Authorization;

public static class AuthorizationConsts
{
	public static readonly TimeSpan TrialPeriodOfEditor;

	public static readonly TimeSpan TrialPeriodOfVision;

	public static readonly TimeSpan DogCheckInterval;

	public static readonly TimeSpan TrialCheckInterval;

	public const ulong DefaultClientLimit = 2uL;

	public const ulong DefaultTunnelLimit = 12uL;

	public const ulong DefaultTagLimit = 2000uL;

	public const string EnvironmentHeaderKey = "environment";

	public const string EnvironmentHeaderValue = "runningtime";

	public const string CMSFolderName = "CMSv2";

	public const string SupervisorFolderName = "Supervisor";

	public const string AuthLicenseFileName = "auth.lic";

	public const string AuthTokenFileName = "token";

	public static Dictionary<string, string> FreeComponents;

	public static Dictionary<string, string> FreeProtocols;

	public const string AuthLicensePublicKey = "MIIBCgKCAQEA38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1QIDAQAB";

	public const string XCaKey = "297881422e36b560a7c5015a7dbee770";

	public const string AppSecretKey = "9c7e6db1-b76a-48a0-af77-1101ac93d225";

	public static string DataFolderPath
	{
		get
		{
			Environment.SpecialFolder folder = Environment.SpecialFolder.CommonApplicationData;
			if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				folder = Environment.SpecialFolder.ApplicationData;
			}
			return Path.Combine(Environment.GetFolderPath(folder), "CMSv2");
		}
	}

	public static string AuthLicenseFilePath => Path.Combine(DataFolderPath, "auth.lic");

	public static string SnTokenFilePath => Path.Combine(DataFolderPath, "token");

	public static string OldDataFolderPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CMSv2");

	public static string OldAuthLicenseFilePath => Path.Combine(OldDataFolderPath, "Supervisor", "auth.lic");

	public static string OldSnTokenFilePath => Path.Combine(OldDataFolderPath, "Supervisor", "token");

	static AuthorizationConsts()
	{
		TrialPeriodOfEditor = TimeSpan.FromHours(24.0);
		TrialPeriodOfVision = TimeSpan.FromHours(2.0);
		DogCheckInterval = TimeSpan.FromSeconds(5.0);
		TrialCheckInterval = TimeSpan.FromSeconds(5.0);
		FreeComponents = new Dictionary<string, string>
		{
			["PermissionManage"] = "权限管理",
			["ChartLineTrendConfig"] = "趋势配置",
			["LogManage"] = "日志管理"
		};
		FreeProtocols = new Dictionary<string, string>
		{
			["AB_Micro_TCP"] = "AB_Micro_TCP",
			["Beckhoff_ADS_Addr"] = "Beckhoff_ADS_Addr",
			["Beckhoff_ADS_Tag"] = "Beckhoff_ADS_Tag",
			["EtherNet/IP_CIP"] = "EtherNet/IP_CIP",
			["Fins_TCP"] = "Fins_TCP",
			["HostLink"] = "HostLink",
			["KV_HostLinkEth"] = "KV_HostLinkEth",
			["MC3E_Binary_Ethernet"] = "MC3E_Binary_Ethernet",
			["MCA1E_Binary_Ethernet"] = "MCA1E_Binary_Ethernet",
			["Modbus_RTU"] = "Modbus_RTU",
			["Modbus_TCP"] = "Modbus_TCP",
			["OPC_DA"] = "OPC_DA",
			["OPC_UA"] = "OPC_UA",
			["S7_TCP"] = "S7_TCP",
			["S7Comm_Plus"] = "S7Comm_Plus",
			["TCP_Client"] = "TCP_Client",
			["UDP_Client"] = "UDP_Client",
			["Serial_Client"] = "Serial_Client"
		};
		if (!Directory.Exists(DataFolderPath))
		{
			Directory.CreateDirectory(DataFolderPath);
		}
	}

	public static void MigrateV1Auth()
	{
		if (File.Exists(OldSnTokenFilePath) && !File.Exists(SnTokenFilePath))
		{
			File.Copy(OldSnTokenFilePath, SnTokenFilePath);
			if (File.Exists(OldAuthLicenseFilePath) && !File.Exists(AuthLicenseFilePath))
			{
				string licenseContent = File.ReadAllText(OldAuthLicenseFilePath);
				string contents = JsonSerializer.Serialize(new LocalLicense
				{
					AuthorizationType = AuthorizationType.FileLicense,
					FileLicenseVersion = FileLicenseVersion.V1,
					LicenseContent = licenseContent
				}, new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
				File.WriteAllText(AuthLicenseFilePath, contents);
			}
		}
	}
}
