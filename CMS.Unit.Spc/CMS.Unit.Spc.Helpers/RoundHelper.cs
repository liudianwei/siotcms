using System;

namespace CMS.Unit.Spc.Helpers;

public static class RoundHelper
{
	public static double Round0(double value)
	{
		return Round(value, 0);
	}

	public static double Round2(double value)
	{
		return Round(value, 2);
	}

	public static double Round(double value, int precision)
	{
		return Math.Round(value, precision, MidpointRounding.AwayFromZero);
	}
}
