using System.Windows;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Windows;

public partial class TrialView : Window
{
	public TrialView()
	{
		InitializeComponent();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
