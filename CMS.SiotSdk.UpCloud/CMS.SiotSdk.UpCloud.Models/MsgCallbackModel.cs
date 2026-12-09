using System.Collections.Generic;

namespace CMS.SiotSdk.UpCloud.Models;

public class MsgCallbackModel
{
	public string cmd { get; set; }

	public string traceId { get; set; }

	public string requestId { get; set; }

	public Dictionary<string, string> tagDatas { get; set; }
}
