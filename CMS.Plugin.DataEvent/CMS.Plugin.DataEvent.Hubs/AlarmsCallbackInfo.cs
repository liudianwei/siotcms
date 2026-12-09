using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class AlarmsCallbackInfo : CallbackInfo
{
	public BeginAlarmsRequest Request { get; set; }
}
