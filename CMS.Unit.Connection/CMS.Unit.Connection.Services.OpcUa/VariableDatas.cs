using System.Collections.Generic;
using Newtonsoft.Json;

namespace CMS.Unit.Connection.Services.OpcUa;

public class VariableDatas
{
	[JsonProperty("tagDatas")]
	public IDictionary<string, string?> TagDatas { get; set; } = new Dictionary<string, string>();
}
