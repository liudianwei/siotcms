using System;
using System.Runtime.InteropServices;

namespace CMS.SiotSdk.OpcUaServer;

public class OpcUaSdkApiLinux
{
	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SERVER_SDK_Init(string initInfo);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SERVER_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SERVER_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_OPCUA_SERVER_SDK_CreateHandle(string configInfo);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SERVER_SDK_DeleteHandle(IntPtr handle);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern bool SYC_OPCUA_SERVER_SDK_Open(IntPtr handle);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_OPCUA_SERVER_SDK_Close(IntPtr handle);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_OPCUA_SERVER_SDK_Sync(IntPtr handle, string data, int data_len);

	[DllImport("syc_opcua_server_sdk\\linux-x64\\syc_opcua_server_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_OPCUA_SERVER_SDK_Update(IntPtr handle, string data, int data_len);
}
