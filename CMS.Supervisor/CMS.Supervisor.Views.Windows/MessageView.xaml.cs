using System.Windows;
using System.Windows.Markup;

namespace CMS.Supervisor.Views.Windows;

public partial class MessageView : Window
{
	public string Text { get; set; }

	public MessageView()
	{
		InitializeComponent();
		Loaded += MessageView_Loaded;
	}

	private void MessageView_Loaded(object sender, RoutedEventArgs e)
	{
		Tbx.Text = Text;
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
