using System.Collections.Generic;

namespace CMS.Supervisor.Api;

public class UploadProjectResponse
{
	public bool AllSuccess { get; set; } = true;

	public Dictionary<string, string> ConflictProjects { get; set; } = new Dictionary<string, string>();
}
