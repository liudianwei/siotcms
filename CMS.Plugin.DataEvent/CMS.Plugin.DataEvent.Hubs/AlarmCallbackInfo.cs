using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class AlarmCallbackInfo : CallbackInfo
{
	public BeginAlarmRequest Request { get; set; }
}
