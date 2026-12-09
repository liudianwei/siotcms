namespace CMS.Unit.Log.Models;

public class WithTokenLoginLogAddDTO : LoginLogAddDTO
{
	public string Token { get; set; }

	public string UserId { get; set; }

	public string ClientId { get; set; }
}
