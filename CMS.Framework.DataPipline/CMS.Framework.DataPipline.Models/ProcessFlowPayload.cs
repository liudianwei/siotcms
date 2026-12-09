using System.Collections.Generic;

namespace CMS.Framework.DataPipline.Models;

public class ProcessFlowPayload
{
	public IDictionary<string, object> Data { get; set; } = new Dictionary<string, object>();
}
