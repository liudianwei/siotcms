using System;
using System.IO;
using System.Runtime.InteropServices;

namespace CMS.SiotSdk.Core;

public class CloudSdkApiLinux
{
	static CloudSdkApiLinux()
	{
		string path = "./syc_cloud_sdk/linux-x64";
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || !Directory.Exists(path))
		{
			return;
		}
		string[] files = Directory.GetFiles(path);
		foreach (string text in files)
		{
			string fileName = Path.GetFileName(text);
			string text2 = Path.Combine(AppContext.BaseDirectory, fileName);
			if (!File.Exists(text2))
			{
				File.Copy(text, text2);
			}
		}
	}

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_Init(int level);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_COLUD_SDK_SetMsgCallback(IntPtr handle, SYC_MSG_CALLBACK callback, IntPtr context);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_SetEventCallback(IntPtr handle, SYC_EVENT_CALLBACK callback, IntPtr context);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_CLOUD_SDK_CreateHandle(string configInfo);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Start(IntPtr handle);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Stop(IntPtr handle);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_CLOUD_SDK_DeleteHandle(IntPtr handle);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Result(IntPtr handle, IntPtr data, int data_len);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Update(IntPtr handle, IntPtr data, int data_len);

	[DllImport("./syc_cloud_sdk/linux-x64/libsyc_cloud_sdk.so", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_CLOUD_SDK_Sync(IntPtr handle, IntPtr data, int data_len);
}
