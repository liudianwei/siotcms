using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SYC.SIOT.Client.Http;

internal class SDKHttpHelper
{
	private static bool _is64Bit;

	private static SDKHttpHandlePool SDKHttpHandlePool;

	static SDKHttpHelper()
	{
		_is64Bit = Environment.Is64BitProcess;
		SDKHttpHandlePool = new SDKHttpHandlePool(5);
		if (_is64Bit)
		{
			x64SDKHttpApi.SYC_HTTP_CLIENT_SDK_Init(0);
		}
		else
		{
			x86SDKHttpApi.SYC_HTTP_CLIENT_SDK_Init(0);
		}
	}

	public static IntPtr SYC_HTTP_CLIENT_SDK_CreateHandle(bool isLongLink = true)
	{
		if (_is64Bit)
		{
			return x64SDKHttpApi.SYC_HTTP_CLIENT_SDK_CreateHandle(isLongLink);
		}
		return x86SDKHttpApi.SYC_HTTP_CLIENT_SDK_CreateHandle(isLongLink);
	}

	public static void SYC_HTTP_CLIENT_SDK_DeleteHandle(IntPtr handle)
	{
		if (_is64Bit)
		{
			x64SDKHttpApi.SYC_HTTP_CLIENT_SDK_DeleteHandle(handle);
		}
		else
		{
			x86SDKHttpApi.SYC_HTTP_CLIENT_SDK_DeleteHandle(handle);
		}
	}

	public static string Post(string url, string traceId, out int errorCode, string content = null, uint timeOut = 60u)
	{
		errorCode = -99;
		content = content ?? string.Empty;
		using (SDKHttpHandle sDKHttpHandle = SDKHttpHandlePool.RequireHandle())
		{
			IntPtr response_buf = IntPtr.Zero;
			int response_msg_len = 0;
			byte[] bytes = Encoding.UTF8.GetBytes(content);
			IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length + 1);
			for (int i = 0; i < bytes.Length; i++)
			{
				Marshal.WriteByte(intPtr, i, bytes[i]);
			}
			Marshal.WriteByte(intPtr, bytes.Length, 0);
			errorCode = SYC_HTTP_CLIENT_SDK_PostExt2(sDKHttpHandle.Handle, traceId, url, intPtr, bytes.Length, ref response_buf, ref response_msg_len, timeOut);
			Marshal.FreeHGlobal(intPtr);
			byte[] array = new byte[response_msg_len];
			Marshal.Copy(response_buf, array, 0, response_msg_len);
			Marshal.FreeHGlobal(response_buf);
			if (errorCode == 0)
			{
				return Encoding.UTF8.GetString(array);
			}
		}
		return null;
	}

	private static int SYC_HTTP_CLIENT_SDK_PostExt2(IntPtr handle, string traceId, string url, IntPtr request_buf, int request_msg_len, ref IntPtr response_buf, ref int response_msg_len, uint timeout = 60u)
	{
		if (_is64Bit)
		{
			return x64SDKHttpApi.SYC_HTTP_CLIENT_SDK_PostExt2(handle, traceId, url, request_buf, request_msg_len, ref response_buf, ref response_msg_len, timeout);
		}
		return x86SDKHttpApi.SYC_HTTP_CLIENT_SDK_PostExt2(handle, traceId, url, request_buf, request_msg_len, ref response_buf, ref response_msg_len, timeout);
	}
}
