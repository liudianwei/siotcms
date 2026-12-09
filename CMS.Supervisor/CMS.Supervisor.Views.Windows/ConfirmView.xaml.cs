using System.Windows;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Windows;

public partial class ConfirmView : Window
{
	public ConfirmView(string title, string content)
	{
		InitializeComponent();
		Title.Text = title;
		Content.Text = content;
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
