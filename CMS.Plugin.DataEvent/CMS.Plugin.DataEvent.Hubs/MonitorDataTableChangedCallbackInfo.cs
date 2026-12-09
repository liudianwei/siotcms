using CMS.Framework.Models.Hub;

namespace CMS.Plugin.DataEvent.Hubs;

public class MonitorDataTableChangedCallbackInfo : CallbackInfo
{
	/// <summary>
	/// 请求.
	/// </summary>
	public MonitorDataTableChangedRequest Request { get; set; }
}
