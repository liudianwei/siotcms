using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Converters;

internal class NotBooleanToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			return Visibility.Collapsed;
		}
		return ((bool)value) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Visibility visibility))
		{
			return Visibility.Collapsed;
		}
		return visibility == Visibility.Collapsed;
	}
}
