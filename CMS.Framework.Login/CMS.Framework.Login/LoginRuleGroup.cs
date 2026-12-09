using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace CMS.Framework.Login;

public class LoginRuleGroup<TUser> : SortedSet<ILoginRule<TUser>> where TUser : class
{
	public LoginRuleGroup()
		: this((IComparer<ILoginRule<TUser>>?)LoginRuleComparer<TUser>.Instance)
	{
	}

	public LoginRuleGroup(IComparer<ILoginRule<TUser>>? comparer)
		: base(comparer)
	{
	}

	public LoginRuleGroup(IEnumerable<ILoginRule<TUser>> collection)
		: base(collection)
	{
	}

	public LoginRuleGroup(IEnumerable<ILoginRule<TUser>> collection, IComparer<ILoginRule<TUser>>? comparer)
		: base(collection, comparer)
	{
	}

	protected LoginRuleGroup(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public async Task<ILoginRule<TUser>?> FindRuleAsync(CheckPasswordContext<TUser> context)
	{
		using (SortedSet<ILoginRule<TUser>>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ILoginRule<TUser> item = enumerator.Current;
				if (await item.IsAcceptAsync(context))
				{
					return item;
				}
			}
		}
		return null;
	}
}
