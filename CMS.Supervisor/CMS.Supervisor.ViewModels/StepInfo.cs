namespace CMS.Supervisor.ViewModels;

public class StepInfo
{
	public GuideStep Step { get; set; }

	public StepInfo(GuideStep step)
	{
		Step = step;
	}
}
