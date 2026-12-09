using System;

namespace CMS.DataPersistence;

public static class QueryHelper
{
	public static string? TrimZero(string? str)
	{
		ReadOnlySpan<char> span = str;
		if (!span.Contains('.'))
		{
			return str;
		}
		int num = span.Length;
		for (int num2 = num - 1; num2 >= 0; num2--)
		{
			if (span[num2] == '.')
			{
				return new string(span.Slice(0, num2));
			}
			if (span[num2] != '0')
			{
				num = num2;
				break;
			}
		}
		return new string(span.Slice(0, num + 1));
	}

	public static string Round(decimal value, int digit)
	{
		try
		{
			string text = Math.Round(value, digit, MidpointRounding.AwayFromZero).ToString();
			int num = text.IndexOf('.');
			if (num == -1)
			{
				if (digit != 0)
				{
					text = text + "." + new string('0', digit);
				}
			}
			else
			{
				int num2 = digit - (text.Length - num - 1);
				if (num2 > 0)
				{
					text += new string('0', num2);
				}
			}
			return text;
		}
		catch (Exception)
		{
			return value.ToString();
		}
	}
}
