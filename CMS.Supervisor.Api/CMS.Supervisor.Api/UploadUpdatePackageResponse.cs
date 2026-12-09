namespace CMS.Supervisor.Api;

public class UploadUpdatePackageResponse
{
	public string FileName { get; set; } = string.Empty;

	public string FullPath { get; set; } = string.Empty;

	public long Size { get; set; }
}
