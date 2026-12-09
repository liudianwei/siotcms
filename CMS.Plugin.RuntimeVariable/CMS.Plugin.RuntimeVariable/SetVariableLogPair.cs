using System;
using System.Collections.Generic;

namespace CMS.Plugin.RuntimeVariable;

public class SetVariableLogPair
{
	public string UserName { get; set; }

	public string Page { get; set; } = string.Empty;

	public string Component { get; set; } = string.Empty;

	public string Event { get; set; } = string.Empty;

	public DateTime TimeStamp { get; set; }

	public List<SetVariableLogItem> Result { get; set; } = new List<SetVariableLogItem>();
}
