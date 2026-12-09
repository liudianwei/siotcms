namespace CMS.HotPlug.Manager.Models;

public class HotPlugDetailInvalidateResult
{
	public string? PrevFileFullName { get; set; }

	public string? FileFullName { get; set; }

	public bool IsSucceed { get; set; }

	public string? ErrorMsg { get; set; }
}
