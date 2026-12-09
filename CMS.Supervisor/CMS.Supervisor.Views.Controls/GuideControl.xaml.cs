using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Controls;

public partial class GuideControl : UserControl
{
	public GuideControlViewModel ViewModel { get; set; }

	public GuideControl()
	{
		DataContext = this;
		ViewModel = new GuideControlViewModel();
		InitializeComponent();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ViewModel.DbPasswordBox = DbPassword;
		ViewModel.DefaultDbPasswordBox = DefaultDbPassword;
	}
}
