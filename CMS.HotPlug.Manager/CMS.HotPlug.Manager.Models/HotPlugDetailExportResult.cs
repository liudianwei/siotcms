namespace CMS.HotPlug.Manager.Models;

public class HotPlugDetailExportResult
{
	public string? FileFullName { get; set; }

	public string? FileRelativeName { get; set; }

	public bool IsSucceed { get; set; }

	public string? ErrorMsg { get; set; }
}
