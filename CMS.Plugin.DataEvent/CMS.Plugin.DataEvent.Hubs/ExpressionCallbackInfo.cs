using CMS.Framework.Models.Hub;
using CMS.Unit.DataEvent;

namespace CMS.Plugin.DataEvent.Hubs;

public class ExpressionCallbackInfo : CallbackInfo
{
	public BeginExpressionRequest Request { get; set; }

	public DataEventBody DataEventBody { get; set; }
}
