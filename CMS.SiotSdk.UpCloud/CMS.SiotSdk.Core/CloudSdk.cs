using System;
using System.Runtime.InteropServices;

namespace CMS.SiotSdk.Core;

public class CloudSdk
{
	public static void SYC_CLOUD_SDK_Init(int level = 0)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			CloudSdkApiWindows.SYC_CLOUD_SDK_Init(level);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			CloudSdkApiLinux.SYC_CLOUD_SDK_Init(level);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_COLUD_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			CloudSdkApiWindows.SYC_COLUD_SDK_SetMsgCallback(handle, callback, context);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			CloudSdkApiLinux.SYC_COLUD_SDK_SetMsgCallback(handle, callback, context);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_CLOUD_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			CloudSdkApiWindows.SYC_CLOUD_SDK_SetEventCallback(handle, callback, context);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			CloudSdkApiLinux.SYC_CLOUD_SDK_SetEventCallback(handle, callback, context);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static IntPtr SYC_CLOUD_SDK_CreateHandle(string configInfo)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_CreateHandle(configInfo);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_CreateHandle(configInfo);
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_CLOUD_SDK_Start(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_Start(handle);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_Start(handle);
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_CLOUD_SDK_Stop(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_Stop(handle);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_Stop(handle);
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_CLOUD_SDK_DeleteHandle(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			CloudSdkApiWindows.SYC_CLOUD_SDK_DeleteHandle(handle);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			CloudSdkApiLinux.SYC_CLOUD_SDK_DeleteHandle(handle);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_CLOUD_SDK_Result(IntPtr handle, IntPtr data, int data_len)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_Result(handle, data, data_len);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_Result(handle, data, data_len);
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_CLOUD_SDK_Update(IntPtr handle, IntPtr data, int data_len)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_Update(handle, data, data_len);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_Update(handle, data, data_len);
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_CLOUD_SDK_Sync(IntPtr handle, IntPtr data, int data_len)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return CloudSdkApiWindows.SYC_CLOUD_SDK_Sync(handle, data, data_len);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return CloudSdkApiLinux.SYC_CLOUD_SDK_Sync(handle, data, data_len);
		}
		throw new PlatformNotSupportedException();
	}
}
