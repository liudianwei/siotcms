using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public interface IPeripheralData
{
	CMS.Unit.Peripheral.Models.Peripheral? Peripheral { get; }

	PeripheralCapability? Capability { get; }

	string? ChannelId { get; }

	Task WriteAsync(PeripheralDataWriteContext context, CancellationToken token = default(CancellationToken));
}
