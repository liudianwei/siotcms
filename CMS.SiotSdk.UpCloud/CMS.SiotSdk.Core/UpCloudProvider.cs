using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json;

namespace CMS.SiotSdk.Core;

public class UpCloudProvider : IDisposable
{
	private IntPtr handle;

	private SYC_MSG_CALLBACK SYC_MSG_CALLBACK;

	public UpCloudProvider(CloudDevice cloudDevice, SYC_MSG_CALLBACK sYC_MSG_CALLBACK, Func<List<string>, string> funcGetTagValue)
	{
		SYC_MSG_CALLBACK = sYC_MSG_CALLBACK;
		string configInfo = JsonConvert.SerializeObject(cloudDevice);
		handle = CloudSdk.SYC_CLOUD_SDK_CreateHandle(configInfo);
		if (!(handle == IntPtr.Zero))
		{
			CloudSdk.SYC_COLUD_SDK_SetMsgCallback(handle, SYC_MSG_CALLBACK, IntPtr.Zero);
			string json = JsonConvert.SerializeObject(new
			{
				cloudVarialbles = cloudDevice.CloudVariables
			});
			InvokeWithUtf8Buffer(json, (UpCloudProvider provider, IntPtr buffer, int length) => CloudSdk.SYC_CLOUD_SDK_Sync(provider.handle, buffer, length));
			string json2 = funcGetTagValue(cloudDevice.CloudVariables.Select((CloudVariables p) => p.variableName).ToList());
			SYC_CLOUD_SDK_Update(json2);
			CloudSdk.SYC_CLOUD_SDK_Start(handle);
		}
	}

	public static int VariableTypeToInt(string? type)
	{
		return type switch
		{
			"有符号8位整型" => 1, 
			"无符号8位整型" => 2, 
			"有符号16位整型" => 3, 
			"无符号16位整型" => 4, 
			"有符号32位整型" => 5, 
			"无符号32位整型" => 6, 
			"有符号64位整型" => 7, 
			"无符号64付整型" => 8, 
			"F32位浮点数IEEE754" => 9, 
			"F64位浮点数IEEE754" => 10, 
			"字符串" => 11, 
			"宽字符串" => 12, 
			"文本变量8位字符集" => 13, 
			"文本变量16位字符集" => 14, 
			"定时器" => 15, 
			"日期" => 16, 
			"时间" => 17, 
			"日期时间" => 18, 
			"ASCII等集" => 19, 
			"非二进制" => 20, 
			_ => 0, 
		};
	}

	public bool SYC_CLOUD_SDK_Update(string json)
	{
		if (handle == IntPtr.Zero || string.IsNullOrEmpty(json))
		{
			return false;
		}
		return InvokeWithUtf8Buffer(json, (UpCloudProvider provider, IntPtr buffer, int length) => CloudSdk.SYC_CLOUD_SDK_Update(provider.handle, buffer, length)) == 0;
	}

	private int InvokeWithUtf8Buffer(string json, Func<UpCloudProvider, IntPtr, int, int> action)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length + 1);
		try
		{
			Marshal.Copy(bytes, 0, intPtr, bytes.Length);
			Marshal.WriteByte(intPtr, bytes.Length, 0);
			return action(this, intPtr, bytes.Length);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public void Dispose()
	{
		if (handle != IntPtr.Zero)
		{
			CloudSdk.SYC_CLOUD_SDK_Stop(handle);
			CloudSdk.SYC_CLOUD_SDK_DeleteHandle(handle);
			handle = IntPtr.Zero;
		}
	}
}
