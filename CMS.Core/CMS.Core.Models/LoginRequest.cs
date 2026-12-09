namespace CMS.Core.Models;

public class LoginRequest
{
	public string? Identity { get; set; }

	public string UserName { get; set; }

	public string? Password { get; set; }
}
