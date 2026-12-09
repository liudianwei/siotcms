using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using DeviceId;
using DeviceId.Components;

namespace CMS.Framework.Authorization.Utils;

public class WmiMacAddressDeviceIdComponent : IDeviceIdComponent
{
	internal static class MacAddressFormatter
	{
		public static string FormatMacAddress(string input)
		{
			if (input.Length != 12 && input.Length != 16)
			{
				return input;
			}
			IEnumerable<string> source = from x in Enumerable.Range(0, input.Length / 2)
				select input.Substring(x * 2, 2);
			return string.Join(":", source.ToArray());
		}
	}

	private readonly bool _excludeWireless;

	private readonly bool _excludeNonPhysical;

	private readonly bool _excludeUSB;

	public WmiMacAddressDeviceIdComponent(bool excludeWireless, bool excludeNonPhysical, bool excludeUSB)
	{
		_excludeWireless = excludeWireless;
		_excludeNonPhysical = excludeNonPhysical;
		_excludeUSB = excludeUSB;
	}

	public string GetValue()
	{
		try
		{
			return GetValueUsingMsftNetAdapter(_excludeWireless, _excludeNonPhysical, _excludeUSB);
		}
		catch
		{
		}
		try
		{
			return GetValueUsingWin32NetworkAdapter(_excludeWireless, _excludeNonPhysical, _excludeUSB);
		}
		catch
		{
		}
		return new MacAddressDeviceIdComponent(_excludeWireless).GetValue();
	}

	private static string GetValueUsingMsftNetAdapter(bool excludeWireless, bool excludeNonPhysical, bool excludeUSB)
	{
		List<string> list = new List<string>();
		ManagementClass managementClass = new ManagementClass("root/StandardCimv2", "MSFT_NetAdapter", new ObjectGetOptions());
		try
		{
			foreach (ManagementBaseObject instance in managementClass.GetInstances())
			{
				try
				{
					if ((!(instance["ConnectorPresent"] is bool flag) || !excludeNonPhysical || flag) && (!(instance["NdisPhysicalMedium"] is uint num) || !excludeWireless || num != 9) && (!(instance["PNPDeviceID"] is string text) || !excludeUSB || !text.StartsWith("USB")) && instance["PermanentAddress"] is string input)
					{
						list.Add(MacAddressFormatter.FormatMacAddress(input));
					}
				}
				finally
				{
					instance.Dispose();
				}
			}
			list.Sort();
			return (list.Count > 0) ? string.Join(",", list.ToArray()) : string.Empty;
		}
		finally
		{
			((IDisposable)managementClass)?.Dispose();
		}
	}

	private static string GetValueUsingWin32NetworkAdapter(bool excludeWireless, bool excludeNonPhysical, bool excludeUSB)
	{
		List<string> list = new List<string>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select MACAddress, AdapterTypeID, PhysicalAdapter, PNPDeviceID from Win32_NetworkAdapter");
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementBaseObject item in managementObjectCollection)
			{
				try
				{
					if ((!(item["PhysicalAdapter"] is bool flag) || !excludeNonPhysical || flag) && (!(item["AdapterTypeID"] is ushort num) || !excludeWireless || num != 9) && (!(item["PNPDeviceID"] is string text) || !excludeUSB || !text.StartsWith("USB")) && item["MACAddress"] is string text2 && !string.IsNullOrEmpty(text2))
					{
						list.Add(text2);
					}
				}
				finally
				{
					item.Dispose();
				}
			}
			list.Sort();
			return (list.Count > 0) ? string.Join(",", list.ToArray()) : string.Empty;
		}
		finally
		{
			((IDisposable)managementObjectSearcher)?.Dispose();
		}
	}
}
