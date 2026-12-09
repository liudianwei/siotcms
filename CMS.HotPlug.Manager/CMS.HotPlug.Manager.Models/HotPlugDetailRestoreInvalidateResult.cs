namespace CMS.HotPlug.Manager.Models;

public class HotPlugDetailRestoreInvalidateResult
{
	public string? PrevFileFullName { get; set; }

	public string? FileFullName { get; set; }

	public bool IsSucceed { get; set; }

	public string? ErrorMsg { get; set; }
}
