using System.Globalization;

namespace CMS.Host;

public static class EnvHelper
{
	public static bool ICUMode()
	{
		SortVersion version = CultureInfo.InvariantCulture.CompareInfo.Version;
		byte[] array = version.SortId.ToByteArray();
		int num = (array[3] << 24) | (array[2] << 16) | (array[1] << 8) | array[0];
		if (num != 0)
		{
			return num == version.FullVersion;
		}
		return false;
	}
}
