using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CMS.Unit.Authority.Services.Abstractions;

namespace CMS.Unit.Authority.Services;

public class LoginFailCache : ILoginFailCache
{
	private const int LatestLoginFailTime = 10;

	private static readonly IDictionary<Guid, LoginFailCountInfo> LoginFailCountInfos = new ConcurrentDictionary<Guid, LoginFailCountInfo>();

	public int LoginFail(Guid userId)
	{
		if (LoginFailCountInfos.TryGetValue(userId, out LoginFailCountInfo value))
		{
			value.Count++;
			value.LastTime = DateTime.Now;
		}
		else
		{
			value = new LoginFailCountInfo
			{
				Count = 1,
				LastTime = DateTime.Now
			};
			LoginFailCountInfos.Add(userId, value);
		}
		return value.Count;
	}

	public void Remove(Guid userId)
	{
		LoginFailCountInfos.Remove(userId);
	}

	public int ClearTimeout()
	{
		DateTime now = DateTime.Now;
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, LoginFailCountInfo> loginFailCountInfo in LoginFailCountInfos)
		{
			LoginFailCountInfo value = loginFailCountInfo.Value;
			if (now.Subtract(value.LastTime).TotalMinutes > 10.0)
			{
				list.Add(loginFailCountInfo.Key);
			}
		}
		foreach (Guid item in list)
		{
			LoginFailCountInfos.Remove(item);
		}
		return list.Count;
	}
}
