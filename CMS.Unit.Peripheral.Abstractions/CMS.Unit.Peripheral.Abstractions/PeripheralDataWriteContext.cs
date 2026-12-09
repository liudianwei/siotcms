using System.IO;

namespace CMS.Unit.Peripheral.Abstractions;

public readonly struct PeripheralDataWriteContext(Stream stream)
{
	public Stream Stream { get; } = stream;
}
