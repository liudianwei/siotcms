using System;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public static class SingleHelper
{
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
