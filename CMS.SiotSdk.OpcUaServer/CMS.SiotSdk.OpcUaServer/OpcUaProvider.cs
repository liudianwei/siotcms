using System;
using Microsoft.Extensions.Logging;

namespace CMS.SiotSdk.OpcUaServer;

public class OpcUaProvider : IDisposable
{
	private readonly ILogger _logger;

	private IntPtr _handle;

	private SYC_MSG_CALLBACK? _messageCallback;

	private Action<string>? _callbackAction;

	public bool IsDisposed => _handle == IntPtr.Zero;

	public OpcUaProvider(ILogger logger)
	{
		_logger = logger;
	}

	public void Start(string initInfo, string configInfo, string variableList, Action<string> msgCallback)
	{
		OpcUaSdk.SYC_CLOUD_SDK_Init(initInfo);
		_messageCallback = MessageCallback;
		_callbackAction = msgCallback;
		_handle = OpcUaSdk.SYC_OPCUA_SERVER_SDK_CreateHandle(configInfo);
		if (_handle == IntPtr.Zero)
		{
			throw new ApplicationException("创建句柄出错，OpcUaSdk返回的句柄为空。");
		}
		if (!OpcUaSdk.SYC_OPCUA_SERVER_SDK_Open(_handle))
		{
			OpcUaSdk.SYC_OPCUA_SERVER_SDK_DeleteHandle(_handle);
			throw new ApplicationException("打开OPCUA服务连接出错，详情查看SDK日志。");
		}
		int num = OpcUaSdk.SYC_OPCUA_SERVER_SDK_Sync(_handle, variableList, variableList.Length);
		if (num != 0)
		{
			OpcUaSdk.SYC_OPCUA_SERVER_SDK_DeleteHandle(_handle);
			throw new ApplicationException("同步数据出错，OpcUaSdk返回的错误码为：" + num);
		}
		OpcUaSdk.SYC_OPCUA_SERVER_SDK_SetMsgCallback(_handle, _messageCallback, IntPtr.Zero);
	}

	public bool UpdateVariables(string data)
	{
		_logger.LogInformation("即将发送到OpuCaSdk的变量数据为：" + data);
		int num = OpcUaSdk.SYC_OPCUA_SERVER_SDK_Update(_handle, data, data.Length);
		if (num != 0)
		{
			_logger.LogWarning("更新变量值出错，OpcUaSdk返回的错误码为：" + num);
			return false;
		}
		return true;
	}

	public void Dispose()
	{
		if (_handle != IntPtr.Zero)
		{
			OpcUaSdk.SYC_OPCUA_SERVER_SDK_Close(_handle);
			OpcUaSdk.SYC_OPCUA_SERVER_SDK_DeleteHandle(_handle);
		}
	}

	private void MessageCallback(IntPtr handle, int type, string msg, uint len, IntPtr context)
	{
		_logger.LogInformation("接收到OpcUaSdk的变量消息回调为：" + msg);
		_callbackAction?.Invoke(msg);
	}
}
