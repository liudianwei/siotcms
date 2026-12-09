using System;

namespace SYC.SIOT.Client.Http;

public class SDKHttpHandle : IDisposable
{
	private SDKHttpHandlePool pool;

	public IntPtr Handle { get; set; }

	public SDKHttpHandle(SDKHttpHandlePool _pool)
	{
		pool = _pool;
	}

	public void Dispose()
	{
		pool.Return(this);
	}
}
