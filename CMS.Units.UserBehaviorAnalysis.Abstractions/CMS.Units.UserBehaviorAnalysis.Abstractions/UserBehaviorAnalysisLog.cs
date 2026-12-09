namespace CMS.Units.UserBehaviorAnalysis.Abstractions;

public class UserBehaviorAnalysisLog
{
	public Common Common { get; set; } = new Common();

	public Behavior? Behavior { get; set; }

	public Statistic? Statistic { get; set; }
}
