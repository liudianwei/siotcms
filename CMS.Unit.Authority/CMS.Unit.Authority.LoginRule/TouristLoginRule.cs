using System.Threading.Tasks;
using CMS.Framework.Login;
using CMS.RuntimeDb.Models.Entities;

namespace CMS.Unit.Authority.LoginRule;

public class TouristLoginRule : ILoginRule<CMSUser>
{
	private static readonly Task<bool> trueTask = Task.FromResult(result: true);

	private static readonly Task<bool> falseTask = Task.FromResult(result: false);

	public int Order { get; set; } = 1;

	public Task<bool> CheckPasswordAsync(CheckPasswordContext<CMSUser> context)
	{
		return trueTask;
	}

	public Task<bool> IsAcceptAsync(CheckPasswordContext<CMSUser> context)
	{
		if (context.User.Name == "Tourist" && context.User.PasswordHash == null)
		{
			return trueTask;
		}
		return falseTask;
	}
}
