using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class StreamPeripheralData : IPeripheralData
{
	public Stream Stream { get; }

	public CMS.Unit.Peripheral.Models.Peripheral? Peripheral { get; set; }

	public PeripheralCapability? Capability { get; set; }

	public string? ChannelId { get; set; }

	public StreamPeripheralData(Stream stream)
	{
		Stream = stream ?? throw new ArgumentNullException("stream");
	}

	public Task WriteAsync(PeripheralDataWriteContext context, CancellationToken token = default(CancellationToken))
	{
		return Stream.CopyToAsync(context.Stream, token);
	}
}
