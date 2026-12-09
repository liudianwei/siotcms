namespace CMS.Supervisor.Models;

public class LoginSettings
{
	public bool EnableAutoLogout { get; set; }

	public double? LogoutMinutes { get; set; }

	public LogoutTypes LogoutTypes { get; set; }

	public int? LogoutView { get; set; }
}
