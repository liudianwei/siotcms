using System;
using System.Globalization;
using System.Windows.Data;

namespace CMS.Supervisor.Views.Windows;

public class DataStoreMakeArrayConverter : IValueConverter
{
	public static DataStoreMakeArrayConverter Instance { get; } = new DataStoreMakeArrayConverter();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is DataStore dataStore)
		{
			return new DataStore[1] { dataStore };
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
