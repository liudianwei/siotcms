namespace CMS.Supervisor.Models;

public class UpdateInfo
{
	public long VersionSequence { get; set; }

	public long PatchSequence { get; set; }

	public long SkipVersionSequence { get; set; }

	public long SkipPatchSequence { get; set; }
}
