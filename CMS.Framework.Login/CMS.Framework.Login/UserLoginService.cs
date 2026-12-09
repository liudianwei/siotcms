using System;
using System.Threading.Tasks;
using Ao.Cache;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SecurityLogin.Mode.RSA;

namespace CMS.Framework.Login;

public class UserLoginService<TUser> : RSALoginService where TUser : class
{
	public UserManager<TUser> UserManager { get; }

	public LoginRuleGroup<TUser> LoginRuleGroup { get; }

	public IServiceScopeFactory ServiceScopeFactory { get; }

	public UserLoginService(ILockerFactory lockerFactory, ICacheVisitor cacheVisitor, UserManager<TUser> userManager, LoginRuleGroup<TUser> loginRuleGroup, IServiceScopeFactory serviceScopeFactory)
		: base(lockerFactory, cacheVisitor)
	{
		ServiceScopeFactory = serviceScopeFactory;
		LoginRuleGroup = loginRuleGroup;
		UserManager = userManager;
	}

	public Task<CheckPasswordResult<TUser>> CheckPasswordByNameAsync(string? identity, string userName, string? passwordHash)
	{
		return CheckPasswordAsync(identity, () => UserManager.FindByNameAsync(userName), passwordHash);
	}

	public Task<CheckPasswordResult<TUser>> CheckPasswordByIdAsync(string? identity, string userId, string? passwordHash)
	{
		return CheckPasswordAsync(identity, () => UserManager.FindByIdAsync(userId), passwordHash);
	}

	private async Task<CheckPasswordResult<TUser>> CheckPasswordAsync(string? identity, Func<Task<TUser>> getUserFunc, string? passwordHash)
	{
		CheckPasswordContext<TUser> ctx = null;
		try
		{
			TUser val = await getUserFunc();
			if (val == null)
			{
				return new CheckPasswordResult<TUser>(null, UserLoginResultTypes.NoSuchUser, null);
			}
			ctx = new CheckPasswordContext<TUser>(this, identity, val, passwordHash);
			ILoginRule<TUser> loginRule = await LoginRuleGroup.FindRuleAsync(ctx);
			if (loginRule == null)
			{
				return new CheckPasswordResult<TUser>(null, UserLoginResultTypes.NoLoginRule, ctx);
			}
			return new CheckPasswordResult<TUser>(null, (!(await loginRule.CheckPasswordAsync(ctx))) ? UserLoginResultTypes.PasswordError : UserLoginResultTypes.Succeed, ctx);
		}
		catch (Exception exception)
		{
			return new CheckPasswordResult<TUser>(exception, UserLoginResultTypes.FailDecryptPassword, ctx);
		}
	}
}
