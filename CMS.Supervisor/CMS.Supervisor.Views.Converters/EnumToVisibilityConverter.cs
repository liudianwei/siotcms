using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Converters;

internal class EnumToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is string value2))
		{
			throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
		}
		if (!Enum.IsDefined(value.GetType(), value))
		{
			throw new ArgumentException("ExceptionEnumToBooleanConverterValueMustBeAnEnum");
		}
		return (!Enum.Parse(value.GetType(), value2).Equals(value)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(parameter is string value2))
		{
			throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName");
		}
		return Enum.Parse(value.GetType(), value2);
	}
}
