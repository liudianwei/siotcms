using System.Collections.Generic;
using System.Linq;

namespace CMS.Unit.Formula.Helpers;

public static class ToolHelper
{
	public static string GetCopyName(List<string>? nameList, string targetName)
	{
		List<string> list = nameList.Where((string item) => item.Contains(targetName) && item.Length == targetName.Length + 2).ToList();
		int num = 0;
		foreach (string item in list)
		{
			if (int.TryParse(item.Split('-').Last(), out var result) && result > num)
			{
				num = result;
			}
		}
		return $"{targetName}-{num + 1}";
	}
}
