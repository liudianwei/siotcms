using System;
using System.Globalization;
using System.Windows.Data;

namespace CMS.Supervisor.ViewModels;

public class ScreenTypeBoolConverter : IValueConverter
{
	public MulityScreenTypes Type { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is MulityScreenTypes mulityScreenTypes)
		{
			return mulityScreenTypes == Type;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
