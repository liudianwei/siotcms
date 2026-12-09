using System.Windows;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectRestoreModeWindow : Window
{
	public bool IsData { get; set; }

	public bool IsDatAndStruct { get; set; }

	public ProjectRestoreModeWindow()
	{
		InitializeComponent();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		IsData = OnlyData.IsChecked == true;
		IsDatAndStruct = DataAndStruct.IsChecked == true;
		DialogResult = true;
		Close();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
