using System.Collections.Generic;

namespace CMS.Unit.Log.Models;

public class DeviceLogAddDTO : LoginLogAddDTO
{
	public string Source { get; set; } = string.Empty;

	public string Device { get; set; }

	public string Group { get; set; }

	public string TagName { get; set; }

	public int? TagDataType { get; set; }

	public string? PreTagValue { get; set; }

	public string? CurrentTagValue { get; set; }

	public string TagDescription { get; set; }

	public string? Page { get; set; }

	public string? Component { get; set; }

	public string? Event { get; set; }

	public Dictionary<string, string> DynamicParams { get; set; }
}
