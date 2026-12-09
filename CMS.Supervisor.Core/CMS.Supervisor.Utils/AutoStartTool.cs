using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace CMS.Supervisor.Utils;

public static class AutoStartTool
{
	public const string RunKeyName = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";

	public static bool SetAutoStart(bool enable, string appName, bool force = false)
	{
		try
		{
			bool flag = IsEnableAutoStart(appName);
			if (enable && (force || !flag))
			{
				EnableAutoStart(appName);
			}
			else if (!enable && (force | flag))
			{
				DisableAutoStart(appName);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsEnableAutoStart(string appName)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			if (registryKey == null)
			{
				return false;
			}
			object value = registryKey.GetValue(appName);
			if (value != null)
			{
				return value.ToString() == GetAutoStartValue();
			}
			return false;
		}
		return false;
	}

	private static string GetAutoStartValue()
	{
		return "cmd /c start \"\" \"" + Process.GetCurrentProcess().MainModule?.FileName + "\"";
	}

	private static void EnableAutoStart(string appName)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			RegistryKey? registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			string autoStartValue = GetAutoStartValue();
			registryKey?.SetValue(appName, autoStartValue);
			registryKey?.Close();
		}
		ClearOldAutoStart(appName);
	}

	private static void DisableAutoStart(string appName)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			RegistryKey? registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
			registryKey?.DeleteValue(appName);
			registryKey?.Close();
		}
	}

	private static void ClearOldAutoStart(string appName)
	{
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return;
		}
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);
		if (registryKey != null)
		{
			if (registryKey.GetValueNames().Any((string x) => x == appName))
			{
				registryKey.DeleteValue(appName);
			}
			registryKey.Close();
		}
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = "sc.exe",
			Arguments = "delete \"CMS_StartPreheat\"",
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true
		});
		process.WaitForExit();
	}
}
