namespace CMS.Supervisor.Api.Models;

public class DatabaseSizeInfoItem
{
	public string ProjectId { get; set; }

	public long Size { get; set; }

	public DatabaseSizeInfoItem(string projectId, long size)
	{
		ProjectId = projectId;
		Size = size;
	}
}
