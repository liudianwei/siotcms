using System;
using System.Globalization;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Converters;

internal class BooleanReverseConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			throw new ArgumentException("ExceptionBooleanReverseConverterValueMustBeAnBoolean");
		}
		return !(bool)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is bool))
		{
			throw new ArgumentException("ExceptionBooleanReverseConverterValueMustBeAnBoolean");
		}
		return !(bool)value;
	}
}
