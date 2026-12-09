using System;
using System.Windows;

namespace Wpf.Ui.Controls;

internal static class UiElementExtensions
{
	public static bool IsMouseOverElement(this UIElement element, nint lParam)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (lParam == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			Point point = new Point((double)Get_X_LParam(lParam), (double)Get_Y_LParam(lParam));
			Rect val = new Rect(default(Point), element.RenderSize);
			Point val2 = element.PointFromScreen(point);
			return val.Contains(val2);
		}
		catch
		{
			return false;
		}
	}

	private static int Get_X_LParam(nint lParam)
	{
		return (short)(((IntPtr)lParam).ToInt32() & 0xFFFF);
	}

	private static int Get_Y_LParam(nint lParam)
	{
		return (short)(((IntPtr)lParam).ToInt32() >> 16);
	}
}
