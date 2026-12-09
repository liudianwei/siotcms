using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace Ao.Lang;

public static class LanguageServiceExtensions
{
	public const string DefaultLookupFolder = "Strings";

	public static ILanguageService AddJsonByFileName(this ILanguageService sources)
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Strings");
		return sources.AddJsonByFileName(path, SearchOption.AllDirectories, reloadOnChanged: false);
	}

	public static ILanguageService AddJsonByFileName(this ILanguageService sources, string path)
	{
		return sources.AddJsonByFileName(path, SearchOption.AllDirectories, reloadOnChanged: false);
	}

	public static ILanguageService AddJsonByFileName(this ILanguageService sources, string path, SearchOption searchOption)
	{
		return sources.AddJsonByFileName(path, searchOption, reloadOnChanged: false);
	}

	public static ILanguageService AddJsonByFileName(this ILanguageService sources, string path, SearchOption searchOption, bool reloadOnChanged)
	{
		if (sources == null)
		{
			throw new ArgumentNullException("sources");
		}
		if (string.IsNullOrWhiteSpace(path))
		{
			throw new ArgumentNullException("path");
		}
		IEnumerable<string> enumerable = Directory.EnumerateFiles(path, "*.json", searchOption);
		foreach (string item in enumerable)
		{
			try
			{
				string text = Path.GetFileNameWithoutExtension(item).Split('.').Last();
				if (text.Contains("-"))
				{
					text = ((text == "zh-CN") ? "zh-Hans" : text.Substring(0, text.IndexOf('-')));
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(text);
					sources.EnsureGetLangNode(cultureInfo.Name).AddJsonFile(item, optional: true, reloadOnChanged);
				}
			}
			catch (Exception)
			{
			}
		}
		foreach (string item2 in enumerable)
		{
			try
			{
				string text2 = Path.GetFileNameWithoutExtension(item2).Split('.').Last();
				if (!text2.Contains("-"))
				{
					CultureInfo cultureInfo2 = CultureInfo.GetCultureInfo(text2.Replace("_", "-"));
					sources.EnsureGetLangNode(cultureInfo2.Name).AddJsonFile(item2, optional: true, reloadOnChanged);
				}
			}
			catch (Exception)
			{
			}
		}
		return sources;
	}
}
