using System;
using System.Linq;

namespace CMS.Supervisor.Utils;

public static class RandomHelper
{
	public static string GetRandomString(int length)
	{
		Random random = new Random();
		return new string((from s in Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", length)
			select s[random.Next(s.Length)]).ToArray());
	}
}
