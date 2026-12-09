using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class StringPeripheralData : IPeripheralData
{
	public string Text { get; }

	public Encoding Encoding { get; }

	public CMS.Unit.Peripheral.Models.Peripheral? Peripheral { get; set; }

	public PeripheralCapability? Capability { get; set; }

	public string? ChannelId { get; set; }

	public StringPeripheralData(string text)
		: this(text, System.Text.Encoding.UTF8)
	{
	}

	public StringPeripheralData(string text, Encoding encoding)
	{
		Text = text;
		Encoding = encoding;
	}

	public async Task WriteAsync(PeripheralDataWriteContext context, CancellationToken token = default(CancellationToken))
	{
		byte[] bytes = Encoding.GetBytes(Text);
		await context.Stream.WriteAsync(bytes, token);
	}
}
