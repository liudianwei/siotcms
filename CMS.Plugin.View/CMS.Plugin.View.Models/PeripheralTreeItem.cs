using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;

namespace CMS.Plugin.View.Models;

public class PeripheralTreeItem
{
	public Peripheral Peripheral { get; set; }

	public PeripheralStats? Status { get; set; }

	public string? ExceptionMessage { get; set; }
}
