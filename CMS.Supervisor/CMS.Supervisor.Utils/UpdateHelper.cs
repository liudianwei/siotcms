using System;
using System.Collections.Generic;
using System.IO;

namespace CMS.Supervisor.Utils;

public class UpdateHelper
{
	private static string? _updaterTempPath;

	public static string GetTempUpdaterPath(List<string> blacklist)
	{
		if (string.IsNullOrEmpty(_updaterTempPath))
		{
			string text = Path.Combine(AppContext.BaseDirectory);
			string text2 = Path.Combine(AppConsts.DataFolderPath, "updater");
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			FileUtilHelper.CopyDirectory(text, text2, blacklist);
			_updaterTempPath = text2;
		}
		return _updaterTempPath;
	}
}
