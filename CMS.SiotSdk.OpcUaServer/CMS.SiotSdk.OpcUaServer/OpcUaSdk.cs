using System;
using System.Runtime.InteropServices;

namespace CMS.SiotSdk.OpcUaServer;

public class OpcUaSdk
{
	public static void SYC_CLOUD_SDK_Init(string initInfo)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_Init(initInfo);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_Init(initInfo);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_OPCUA_SERVER_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_SetEventCallback(handle, callback, context);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_SetEventCallback(handle, callback, context);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_OPCUA_SERVER_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_SetMsgCallback(handle, callback, context);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_SetMsgCallback(handle, callback, context);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static IntPtr SYC_OPCUA_SERVER_SDK_CreateHandle(string configInfo)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_CreateHandle(configInfo);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_CreateHandle(configInfo);
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_OPCUA_SERVER_SDK_DeleteHandle(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_DeleteHandle(handle);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_DeleteHandle(handle);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static bool SYC_OPCUA_SERVER_SDK_Open(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_Open(handle);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_Open(handle);
		}
		throw new PlatformNotSupportedException();
	}

	public static void SYC_OPCUA_SERVER_SDK_Close(IntPtr handle)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_Close(handle);
			return;
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_Close(handle);
			return;
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_OPCUA_SERVER_SDK_Sync(IntPtr handle, string data, int data_len)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_Sync(handle, data, data_len);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_Sync(handle, data, data_len);
		}
		throw new PlatformNotSupportedException();
	}

	public static int SYC_OPCUA_SERVER_SDK_Update(IntPtr handle, string data, int data_len)
	{
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return OpcUaSdkApiWindows.SYC_OPCUA_SERVER_SDK_Update(handle, data, data_len);
		}
		if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
		{
			return OpcUaSdkApiLinux.SYC_OPCUA_SERVER_SDK_Update(handle, data, data_len);
		}
		throw new PlatformNotSupportedException();
	}
}
