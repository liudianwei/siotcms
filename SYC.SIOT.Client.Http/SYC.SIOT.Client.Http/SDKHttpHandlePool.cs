using System;
using System.Collections.Generic;

namespace SYC.SIOT.Client.Http;

public class SDKHttpHandlePool
{
	private Queue<IntPtr> _freeQueue;

	public SDKHttpHandlePool(int count)
	{
		_freeQueue = new Queue<IntPtr>();
		Extend(count);
	}

	private void Extend(int count)
	{
		for (int i = 0; i < count; i++)
		{
			_freeQueue.Enqueue(SDKHttpHelper.SYC_HTTP_CLIENT_SDK_CreateHandle());
		}
	}

	public void Return(SDKHttpHandle handle)
	{
		lock (this)
		{
			_freeQueue.Enqueue(handle.Handle);
		}
	}

	public SDKHttpHandle RequireHandle()
	{
		lock (this)
		{
			if (_freeQueue.Count > 0)
			{
				return new SDKHttpHandle(this)
				{
					Handle = _freeQueue.Dequeue()
				};
			}
			return new SDKHttpHandle(this)
			{
				Handle = SDKHttpHelper.SYC_HTTP_CLIENT_SDK_CreateHandle()
			};
		}
	}

	~SDKHttpHandlePool()
	{
		if (_freeQueue.Count <= 0)
		{
			return;
		}
		foreach (IntPtr item in _freeQueue)
		{
			SDKHttpHelper.SYC_HTTP_CLIENT_SDK_DeleteHandle(item);
		}
	}
}
