using System;
using System.Runtime.InteropServices;

namespace SYC.SIOT.Client.Http;

internal class x86SDKHttpApi
{
	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_HTTP_CLIENT_SDK_Init(int type);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SYC_HTTP_CLIENT_SDK_CreateHandle(bool isLongLink = true);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void SYC_HTTP_CLIENT_SDK_DeleteHandle(IntPtr handle);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_Post(IntPtr handle, string url, IntPtr request_buf, int request_msg_len, byte[] response_buf, int response_buf_len, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_Get(IntPtr handle, string url, byte[] response_buf, int response_buf_len, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_PostExt(IntPtr handle, string traceId, string url, IntPtr request_buf, int request_msg_len, byte[] response_buf, int response_buf_len, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_GetExt(IntPtr handle, string traceId, string url, byte[] response_buf, int response_buf_len, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_PostExt2(IntPtr handle, string traceId, string url, IntPtr request_buf, int request_msg_len, ref IntPtr response_buf, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_GetExt2(IntPtr handle, string traceId, string url, IntPtr response_buf, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_PostExt3(IntPtr handle, string url, IntPtr request_buf, int request_msg_len, IntPtr response_buf, ref int response_msg_len, uint timeout = 60u);

	[DllImport("syc_http_client_sdk_32bit\\lib\\syc_http_client_sdk.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int SYC_HTTP_CLIENT_SDK_GetExt3(IntPtr handle, string url, IntPtr response_buf, ref int response_msg_len, uint timeout = 60u);
}
