namespace CMS.Plugin.DataEvent.Hubs;

public class OnReceivedExpressionEventArgs : BeginExpressionRequest
{
	public string CallbackId { get; set; }
}
