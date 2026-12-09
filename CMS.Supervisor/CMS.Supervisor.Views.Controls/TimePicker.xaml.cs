using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Controls;

public partial class TimePicker : UserControl
{
	public static readonly DependencyProperty TimeProperty = DependencyProperty.Register("Time", typeof(TimeSpan), typeof(TimePicker), new PropertyMetadata((object)default(TimeSpan)));

	public TimeSpan Time
	{
		get
		{
			return (TimeSpan)((DependencyObject)this).GetValue(TimeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TimeProperty, (object)value);
		}
	}

	public event Action<TimeSpan>? TimeChanged;

	public TimePicker()
	{
		InitializeComponent();
	}

	public void Update(TimeSpan time)
	{
		Hour.SelectedIndex = time.Hours;
		Minute.SelectedIndex = time.Minutes;
		Second.SelectedIndex = time.Seconds;
		Time = time;
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (Hour != null && Minute != null && Second != null)
		{
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			if (Hour.SelectedItem is ComboBoxItem { Content: var content })
			{
				int.TryParse(content?.ToString(), out result);
			}
			else
				_ = 0;
			if (Minute.SelectedItem is ComboBoxItem { Content: var content2 })
			{
				int.TryParse(content2?.ToString(), out result2);
			}
			else
				_ = 0;
			if (Second.SelectedItem is ComboBoxItem { Content: var content3 })
			{
				int.TryParse(content3?.ToString(), out result3);
			}
			else
				_ = 0;
			TimeSpan obj = (Time = new TimeSpan(result, result2, result3));
			TimeChanged?.Invoke(obj);
		}
	}

	static TimePicker()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
