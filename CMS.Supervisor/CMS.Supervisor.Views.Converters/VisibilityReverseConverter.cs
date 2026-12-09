using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Converters;

internal class VisibilityReverseConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Visibility))
		{
			throw new ArgumentException("ExceptionVisibilityReverseConverterValueMustBeAnVisibility");
		}
		if ((value is Visibility visibility && visibility - 1 <= Visibility.Hidden) ? true : false)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is Visibility))
		{
			throw new ArgumentException("ExceptionVisibilityReverseConverterValueMustBeAnVisibility");
		}
		if ((value is Visibility visibility && visibility - 1 <= Visibility.Hidden) ? true : false)
		{
			return Visibility.Visible;
		}
		return Visibility.Collapsed;
	}
}
