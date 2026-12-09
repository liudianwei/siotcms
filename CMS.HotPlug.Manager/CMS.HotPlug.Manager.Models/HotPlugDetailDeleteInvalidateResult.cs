namespace CMS.HotPlug.Manager.Models;

public class HotPlugDetailDeleteInvalidateResult
{
	public string? FileFullName { get; set; }

	public bool IsSucceed { get; set; }

	public string? ErrorMsg { get; set; }
}
