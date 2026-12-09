using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

using DataGrid = Wpf.Ui.Controls.DataGrid;
using Button = Wpf.Ui.Controls.Button;

namespace CMS.Supervisor.Views.Pages;

public partial class PluginInstallView : UiWindow, INavigableView<PluginInstallViewModel>
{

	public PluginInstallViewModel ViewModel { get; }

	public PluginInstallView(PluginInstallViewModel viewModel)
	{
		ViewModel = viewModel;
		ViewModel.View = (Window)(object)this;
		((FrameworkElement)this).DataContext = ViewModel;
		InitializeComponent();
	}

	private void TitleBar_CloseClicked(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
	}


}
