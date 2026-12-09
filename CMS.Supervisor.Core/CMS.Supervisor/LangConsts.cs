using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace CMS.Supervisor;

public static class LangConsts
{
	public const string DefaultLang = "zh-Hans";

	public const string LangFolderName = "langs";

	public static string[] GetSupportedLangs()
	{
		return GetSupportedLangsFromFolder();
	}

	public static string GetLangFolderPath()
	{
		return Path.Combine(AppContext.BaseDirectory, "langs");
	}

	public static string[] GetLangFilesPath(string lang)
	{
		string langFolderPath = GetLangFolderPath();
		if (!Directory.Exists(langFolderPath))
		{
			return Array.Empty<string>();
		}
		lang = lang.Replace("-", "_");
		return (from x in Directory.GetFiles(langFolderPath)
			where Path.GetFileNameWithoutExtension(x).Split('.').LastOrDefault() == lang
			select x).ToArray();
	}

	private static string[] GetSupportedLangsFromFolder()
	{
		string langFolderPath = GetLangFolderPath();
		if (!Directory.Exists(langFolderPath))
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		string[] files = Directory.GetFiles(langFolderPath);
		foreach (string path in files)
		{
			try
			{
				string text = Path.GetFileNameWithoutExtension(path).Split('.').Last();
				if (!text.Contains("-"))
				{
					text = text.Replace("_", "-");
					if (!list.Contains(text))
					{
						CultureInfo cultureInfo = CultureInfo.GetCultureInfo(text);
						list.Add(cultureInfo.Name);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		return list.ToArray();
	}

	public static string GetPreferenceLang()
	{
		string text = FindLangFromCulture(GetSupportedLangs(), CultureInfo.CurrentCulture);
		if (text != null)
		{
			return text;
		}
		return "zh-Hans";
		static string? FindLangFromCulture(string[] langNames, CultureInfo culture)
		{
			if (Enumerable.Contains(langNames, culture.Name))
			{
				return culture.Name;
			}
			if (culture.Parent != null && !string.IsNullOrEmpty(culture.Parent.Name))
			{
				return FindLangFromCulture(langNames, culture.Parent);
			}
			return null;
		}
	}
}
