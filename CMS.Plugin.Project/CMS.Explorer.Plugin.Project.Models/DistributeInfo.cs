namespace CMS.Explorer.Plugin.Project.Models;

/// <summary>
/// 下载信息
/// </summary>
public class DistributeInfo
{
	public long ProjectId { get; set; }

	public int EnvirommentId { get; set; }

	public DownloadType DownloadType { get; set; }

	public CommunicationMethods CommunicationMethods { get; set; }

	public string AccessPassword { get; set; }
}
