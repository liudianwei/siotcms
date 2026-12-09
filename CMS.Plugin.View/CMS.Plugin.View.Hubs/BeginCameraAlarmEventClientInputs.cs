using CMS.Unit.Peripheral;

namespace CMS.Plugin.View.Hubs;

public class BeginCameraAlarmEventClientInputs
{
	public string Type { get; set; }

	public BeginPeripheralDataEventRequest Params { get; set; }

	public string CallbackId { get; set; }
}
