using System.Collections.Generic;

namespace CMS.Supervisor.Api;

public class UploadPluginResponse
{
	public bool AllSuccess { get; set; } = true;

	public Dictionary<string, string> ConflictPlugins { get; set; } = new Dictionary<string, string>();
}
