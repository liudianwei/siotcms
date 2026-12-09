using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CMS.HotPlug.Core.Utils;

public class UpgradeHelper
{
	public static string AnalyseMainVersion(string value)
	{
		if (value != null)
		{
			return string.Join('.', AnalyseVersion(value).Split('.').Take(2));
		}
		return null;
	}

	public static string AnalyseVersion(string value, bool keepV = false)
	{
		if (value != null && !keepV && value.StartsWith("v", StringComparison.OrdinalIgnoreCase))
		{
			return value.Substring(1, value.Length - 1);
		}
		return value;
	}

	public static string AnalyseVersionFromFile(string value, bool keepV = false)
	{
		if (value != null)
		{
			string[] array = value.Split('-');
			if (array.Length > 1)
			{
				return AnalyseVersion(array[1], keepV);
			}
		}
		return null;
	}

	public static List<ServerFileAttributes> GetNewer(List<ServerFileAttributes> files, string currentVersion)
	{
		return (from e in files
			where Path.GetExtension(e.Name).ToLower() == ".zip" && string.Compare(AnalyseVersionFromFile(Path.GetFileNameWithoutExtension(e.Name)), AnalyseVersion(currentVersion)) > 0
			orderby AnalyseVersionFromFile(e.Name)
			select e).ToList();
	}
}
