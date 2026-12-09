using System.Collections.Generic;

namespace CMS.Framework.Login;

public class LoginRuleComparer<TUser> : IComparer<ILoginRule<TUser>> where TUser : class
{
	public static readonly LoginRuleComparer<TUser> Instance = new LoginRuleComparer<TUser>();

	private LoginRuleComparer()
	{
	}

	public int Compare(ILoginRule<TUser>? x, ILoginRule<TUser>? y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (x == null)
		{
			return 1;
		}
		if (y == null)
		{
			return -1;
		}
		if (x.Order == y.Order)
		{
			return 0;
		}
		if (x.Order <= y.Order)
		{
			return 1;
		}
		return -1;
	}
}
