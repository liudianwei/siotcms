using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using DeviceId;
using DeviceId.Encoders;
using DeviceId.Formatters;

namespace CMS.Framework.Authorization.Utils;

public class MachineId
{
	private static string _systemGuid;

	private static readonly DeviceIdManager _deviceIdManager;

	static MachineId()
	{
		_systemGuid = string.Empty;
		HashDeviceIdFormatter formatter = new HashDeviceIdFormatter(() => SHA256.Create(), new Base32ByteArrayEncoder(Base32ByteArrayEncoder.CrockfordAlphabet));
		_deviceIdManager = new DeviceIdManager().AddBuilder(1, (DeviceIdBuilder builder) =>
		{
			builder.AddFileToken(AuthorizationConsts.SnTokenFilePath).OnWindows((WindowsDeviceIdBuilder windows) =>
			{
				windows.AddProcessorId().AddMotherboardSerialNumber().AddSystemDriveSerialNumber()
					.AddMacAddressFromWmi(excludeWireless: true, excludeNonPhysical: true, excludeUSB: true)
					.AddMachineGuid();
			}).UseFormatter(formatter);
		}).AddBuilder(2, (DeviceIdBuilder builder) =>
		{
			builder.AddFileToken(AuthorizationConsts.SnTokenFilePath).OnWindows((WindowsDeviceIdBuilder windows) =>
			{
				windows.AddProcessorId().AddMotherboardSerialNumber().AddSystemDriveSerialNumber()
					.AddMachineGuid();
			}).UseFormatter(formatter);
		});
	}

	public static string Value()
	{
		if (string.IsNullOrEmpty(_systemGuid))
		{
			string deviceId = _deviceIdManager.GetDeviceId(1);
			int length = "$1$".Length;
			string text = new Guid(GetHashBytes(deviceId.Substring(length, deviceId.Length - length))).ToString().ToUpper();
			if (File.Exists(Path.Combine(AuthorizationConsts.DataFolderPath, text + ".info")))
			{
				_systemGuid = text;
			}
			else
			{
				_systemGuid = new Guid(GetHashBytes(_deviceIdManager.GetDeviceId(2))).ToString().ToUpper();
			}
		}
		return _systemGuid;
	}

	public static bool Validate(string serialNumber)
	{
		if (string.IsNullOrEmpty(serialNumber))
		{
			return false;
		}
		return _deviceIdManager.Validate(serialNumber);
	}

	private static byte[] GetHashBytes(string content)
	{
		return MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(content));
	}
}
