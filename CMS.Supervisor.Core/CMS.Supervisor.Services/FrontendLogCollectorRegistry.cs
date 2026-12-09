namespace CMS.Supervisor.Services;

public static class FrontendLogCollectorRegistry
{
	public static IFrontendLogCollectorService? Current { get; set; }
}
