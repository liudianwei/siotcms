using System.Collections.Generic;

namespace CMS.Plugin.Variable.Models.AutoTag;

public class AutoTagItem
{
	public int Index { get; set; }

	public Dictionary<string, object?> FieldValue { get; set; }

	public AutoTagAddInfo TagValue { get; set; }
}
