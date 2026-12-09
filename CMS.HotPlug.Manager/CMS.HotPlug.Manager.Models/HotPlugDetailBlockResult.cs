namespace CMS.HotPlug.Manager.Models;

public class HotPlugDetailBlockResult
{
	public string? SourceFileFullName { get; set; }

	public string? DestFileFullName { get; set; }

	public bool IsSucceed { get; set; }

	public string? ErrorMsg { get; set; }
}
