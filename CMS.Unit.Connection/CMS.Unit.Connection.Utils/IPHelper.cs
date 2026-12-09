using System.Linq;
using System.Text.RegularExpressions;

namespace CMS.Unit.Connection.Utils;

public class IPHelper
{
	public static string[] tails = new string[16]
	{
		"top", "com", "xyz", "xin", "vip", "win", "red", "net", "org", "wang",
		"gov", "edu", "mil", "co", "biz", "name"
	};

	public static bool IsLocalIp(string str)
	{
		return Regex.IsMatch(str, "^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$");
	}

	public static bool IsDomain(string str)
	{
		if (!new Regex("^[a-zA-Z0-9][-a-zA-Z0-9]{0,62}(\\.[a-zA-Z0-9][-a-zA-Z0-9]{0,62})+$").IsMatch(str))
		{
			return false;
		}
		string[] array = str.Split('.');
		if (array.Length < 2 || !Enumerable.Contains(tails, array[^1]))
		{
			return false;
		}
		return true;
	}
}
