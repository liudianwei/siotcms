using System;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class ByteArrayPeripheralData : IPeripheralData
{
	public byte[] Data { get; }

	public int Offset { get; }

	public int Count { get; }

	public CMS.Unit.Peripheral.Models.Peripheral? Peripheral { get; set; }

	public PeripheralCapability? Capability { get; set; }

	public string? ChannelId { get; set; }

	public ByteArrayPeripheralData(byte[] data)
		: this(data, 0, data.Length)
	{
	}

	public ByteArrayPeripheralData(byte[] data, int offset, int count)
	{
		Data = data;
		Offset = offset;
		Count = count;
	}

	public async Task WriteAsync(PeripheralDataWriteContext context, CancellationToken token = default(CancellationToken))
	{
		await context.Stream.WriteAsync(Data.AsMemory(Offset, Count), token);
	}
}
