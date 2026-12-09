using System;
using System.Globalization;
using NPOI.XSSF.UserModel;

namespace CMS.DataPersistence.Export.NPOI;

public struct Rgba
{
	public static Rgba Black => new Rgba
	{
		R = 0,
		G = 0,
		B = 0,
		A = byte.MaxValue
	};

	public byte R { get; set; }

	public byte B { get; set; }

	public byte G { get; set; }

	public byte A { get; set; }

	public int ARGB => (A << 24) | (R << 16) | (G << 8) | B;

	public int RGB => (R << 16) | (G << 8) | B;

	public byte[] RGBArray => new byte[3] { R, G, B };

	public XSSFColor Color => new XSSFColor(RGBArray);

	public static Rgba? ParseColor(string cssColor)
	{
		if (string.IsNullOrEmpty(cssColor))
		{
			return null;
		}
		cssColor = cssColor.Trim();
		if (cssColor.StartsWith("#"))
		{
			byte b;
			byte b2;
			byte b3;
			if (cssColor.Length <= 4)
			{
				b = byte.Parse(cssColor.Substring(1, 1), NumberStyles.HexNumber);
				b2 = byte.Parse(cssColor.Substring(2, 1), NumberStyles.HexNumber);
				b3 = byte.Parse(cssColor.Substring(3, 1), NumberStyles.HexNumber);
				b = (byte)(b * 10 + b);
				b2 = (byte)(b2 * 10 + b2);
				b3 = (byte)(b3 * 10 + b3);
			}
			else
			{
				b = byte.Parse(cssColor.Substring(1, 2), NumberStyles.HexNumber);
				b2 = byte.Parse(cssColor.Substring(3, 2), NumberStyles.HexNumber);
				b3 = byte.Parse(cssColor.Substring(5, 2), NumberStyles.HexNumber);
			}
			byte a = byte.MaxValue;
			if (cssColor.Length > 7)
			{
				a = (byte)((double)(int)byte.Parse(cssColor.Substring(7, 2), NumberStyles.HexNumber) / 255.0);
			}
			return new Rgba
			{
				R = b,
				G = b2,
				B = b3,
				A = a
			};
		}
		if (cssColor.StartsWith("rgb"))
		{
			int num = cssColor.IndexOf('(');
			int num2 = cssColor.IndexOf(')');
			if (num < 0 || num2 < 0)
			{
				throw new FormatException("rgba format error");
			}
			string[] array = cssColor.Substring(num + 1, num2 - num - 1).Split(',');
			byte r = byte.Parse(array[0], CultureInfo.InvariantCulture);
			byte g = byte.Parse(array[1], CultureInfo.InvariantCulture);
			byte b4 = byte.Parse(array[2], CultureInfo.InvariantCulture);
			if (array.Length == 3)
			{
				return new Rgba
				{
					R = r,
					G = g,
					B = b4,
					A = byte.MaxValue
				};
			}
			if (array.Length == 4)
			{
				double num3 = double.Parse(array[3], CultureInfo.InvariantCulture);
				return new Rgba
				{
					R = r,
					G = g,
					B = b4,
					A = (byte)(num3 * 255.0)
				};
			}
		}
		throw new FormatException("Not rgb, rgba or hexa color string");
	}
}
