using System;
using System.Management;
using System.Runtime.InteropServices;

namespace CMS.Supervisor.Utils;

public static class BatteryHelper
{
	public static BatteryInfo? GetBatteryInfo()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			try
			{
				var enumerator = new ManagementObjectSearcher("SELECT * FROM Win32_Battery").Get().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ManagementObject val = (ManagementObject)enumerator.Current;
						if (((ManagementBaseObject)val)["BatteryStatus"] != null)
						{
							return new BatteryInfo
							{
								Name = (((ManagementBaseObject)val)["Name"].ToString() ?? string.Empty),
								Chemistry = Convert.ToInt32(((ManagementBaseObject)val)["Chemistry"]),
								BatteryStatus = Convert.ToInt32(((ManagementBaseObject)val)["BatteryStatus"]),
								EstimatedChargeRemaining = Convert.ToInt32(((ManagementBaseObject)val)["EstimatedChargeRemaining"]),
								EstimatedRunTime = (((ManagementBaseObject)val)["EstimatedRunTime"].ToString() ?? string.Empty),
								Status = (((ManagementBaseObject)val)["Status"].ToString() ?? string.Empty)
							};
						}
					}
				}
				finally
				{
					((IDisposable)enumerator)?.Dispose();
				}
			}
			catch
			{
				return null;
			}
		}
		return null;
	}
}
