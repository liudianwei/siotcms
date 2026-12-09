using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Converters;

internal class EnumsToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (!((parameter as string) ?? throw new ArgumentException("ExceptionEnumToBooleanConverterParameterMustBeAnEnumName")).Split('|').Select((string e) =>
		{
			if (!Enum.IsDefined(value.GetType(), e))
			{
				throw new ArgumentException("ExceptionEnumToBooleanConverterValueMustBeAnEnum");
			}
			return Enum.Parse(value.GetType(), e);
		}).Any((object e) => e.Equals(value))) ? Visibility.Collapsed : Visibility.Visible;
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
