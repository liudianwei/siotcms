using System;

namespace CMS.Supervisor.RemoteServices.Dtos;

public class OnlineUpdateResDto
{
	public long Id { get; set; }

	public AppType AppType { get; set; } = AppType.CmsEditor;

	public UpdateType Type { get; set; } = UpdateType.Version;

	public string ProductVersion { get; set; } = string.Empty;

	public string FileVersion { get; set; } = string.Empty;

	public long VersionSequence { get; set; }

	public string PatchVersion { get; set; }

	public long PatchSequence { get; set; }

	public string Content { get; set; } = string.Empty;

	public string Url { get; set; } = string.Empty;

	public DateTime CreationTime { get; set; }

	public string Remark { get; set; } = string.Empty;
}
