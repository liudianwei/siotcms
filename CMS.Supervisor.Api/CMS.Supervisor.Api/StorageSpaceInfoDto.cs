namespace CMS.Supervisor.Api;

public class StorageSpaceInfoDto
{
	public string LogUsedSize { get; set; } = string.Empty;

	public string LogFreeSize { get; set; } = string.Empty;

	public long LogUsedSizeByte { get; set; }

	public long LogFreeSizeByte { get; set; }

	public string ProjectUsedSize { get; set; } = string.Empty;

	public string ProjectFreeSize { get; set; } = string.Empty;

	public long ProjectUsedSizeByte { get; set; }

	public long ProjectFreeSizeByte { get; set; }
}
