namespace CMS.Supervisor.Models;

public class VersionInfo
{
	public bool Stable { get; set; }

	public string StableCode { get; set; } = string.Empty;

	public string ProductVersion { get; set; } = string.Empty;

	public string FileVersion { get; set; } = string.Empty;

	public string BuildInfoVersion { get; set; } = string.Empty;

	public string BuildingRef { get; set; } = string.Empty;

	public string GitCommitId { get; set; } = string.Empty;

	public string GitCommitDate { get; set; } = string.Empty;

	public string FrontEndBuildInfoVersion { get; set; } = string.Empty;

	public string FrontEndGitCommitId { get; set; } = string.Empty;

	public string BuildDate { get; set; } = string.Empty;
}
