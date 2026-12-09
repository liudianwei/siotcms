using CMS.Framework.DataPipline.Models;

namespace CMS.Plugin.DataEvent.Hubs;

public class BeginExpressionRequest
{
	public string Id { get; set; }

	public string Expression { get; set; }

	public ConditionDetail Condition { get; set; }
}
