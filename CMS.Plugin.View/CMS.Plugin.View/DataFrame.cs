using System;
using System.Buffers;

namespace CMS.Plugin.View;

public readonly struct DataFrame(uint dataType, byte[] data, int length) : IDisposable
{
	public readonly uint DataType = dataType;

	public readonly byte[] Data = data;

	public readonly int Length = length;

	public void Dispose()
	{
		ArrayPool<byte>.Shared.Return(Data);
	}
}
