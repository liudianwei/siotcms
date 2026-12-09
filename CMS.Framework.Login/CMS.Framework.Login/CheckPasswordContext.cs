using System.Threading.Tasks;

namespace CMS.Framework.Login;

public class CheckPasswordContext<TUser> where TUser : class
{
	public UserLoginService<TUser> UserLoginService { get; }

	public string? Identity { get; }

	public TUser User { get; }

	public string? PasswordHash { get; }

	internal CheckPasswordContext(UserLoginService<TUser> loginService, string? identity, TUser user, string? passwordHash)
	{
		UserLoginService = loginService;
		Identity = identity;
		User = user;
		PasswordHash = passwordHash;
	}

	public Task<string> DecryptAsync()
	{
		return UserLoginService.DecryptAsync(Identity, PasswordHash);
	}
}
