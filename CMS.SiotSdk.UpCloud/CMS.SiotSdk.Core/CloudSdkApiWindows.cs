using System;
using System.Runtime.InteropServices;

namespace CMS.SiotSdk.Core;

public class CloudSdkApiWindows
{
	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_Init(int level);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_COLUD_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_CLOUD_SDK_CreateHandle(string configInfo);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Start(IntPtr handle);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Stop(IntPtr handle);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_DeleteHandle(IntPtr handle);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Result(IntPtr handle, IntPtr data, int data_len);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Update(IntPtr handle, IntPtr data, int data_len);

	[DllImport("syc_cloud_sdk\\win-x64\\syc_cloud_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Sync(IntPtr handle, IntPtr data, int data_len);
}
