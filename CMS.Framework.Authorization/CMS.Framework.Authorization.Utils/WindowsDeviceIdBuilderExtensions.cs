using DeviceId;

namespace CMS.Framework.Authorization.Utils;

public static class WindowsDeviceIdBuilderExtensions
{
	public static WindowsDeviceIdBuilder AddMacAddressFromWmi(this WindowsDeviceIdBuilder builder, bool excludeWireless, bool excludeNonPhysical, bool excludeUSB)
	{
		return builder.AddComponent("MACAddress", new WmiMacAddressDeviceIdComponent(excludeWireless, excludeNonPhysical, excludeUSB));
	}
}
