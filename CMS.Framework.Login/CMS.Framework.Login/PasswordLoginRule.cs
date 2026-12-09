using System;
using System.Threading.Tasks;

namespace CMS.Framework.Login;

public class PasswordLoginRule<TUser> : ILoginRule<TUser> where TUser : class
{
	public int Order { get; set; } = int.MinValue;

	public async Task<bool> CheckPasswordAsync(CheckPasswordContext<TUser> context)
	{
		_ = 1;
		try
		{
			string password = await context.DecryptAsync();
			return await context.UserLoginService.UserManager.CheckPasswordAsync(context.User, password);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public Task<bool> IsAcceptAsync(CheckPasswordContext<TUser> context)
	{
		return ConstTasks.trueTask;
	}
}
