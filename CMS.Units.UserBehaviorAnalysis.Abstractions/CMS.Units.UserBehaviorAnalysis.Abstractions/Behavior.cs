namespace CMS.Units.UserBehaviorAnalysis.Abstractions;

public class Behavior
{
	public string? ModuleType { get; set; }

	public string? ModuleCode { get; set; }

	public string? PageCode { get; set; }

	public string? ElementMainType { get; set; }

	public string? ElementSubType { get; set; }

	public string? ElementCode { get; set; }

	public string? Action { get; set; }

	public double? DurationSpan { get; set; }
}
