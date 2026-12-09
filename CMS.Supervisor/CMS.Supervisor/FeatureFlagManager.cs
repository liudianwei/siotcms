namespace CMS.Supervisor;

public class FeatureFlagManager
{
	public static bool IsBetaVersion { get; } = DetermineIfBeta();

	private static bool DetermineIfBeta()
	{
		return false;
	}
}
