namespace CMS.Plugin.DataMiningTry.Services;

public class ErrorRecorder
{
	public int Index { get; set; }

	public int Dataindex { get; set; }

	public MiningRecord Prev { get; set; }

	public MiningRecord Target { get; set; }

	public MiningRecord Next { get; set; }

	public ErrorRecordeTypes Type { get; set; }

	public string? Elapsedtime { get; set; }

	public object Actual { get; set; }
}
