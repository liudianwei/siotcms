using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Windows;

internal class RevVisibilityConverter : IValueConverter
{
	public static readonly RevVisibilityConverter Instance = new RevVisibilityConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Visibility)
		{
			return ((Visibility)value == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible;
		}
		if (value is bool flag)
		{
			return !flag;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
