using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

using PasswordBox = Wpf.Ui.Controls.PasswordBox;

namespace CMS.Supervisor.Views.Pages;

public partial class ServerPage : UiPage, INavigableView<ServerViewModel>
{

	public ServerViewModel ViewModel { get; }

	public ServerPage(ServerViewModel viewModel)
	{
		ViewModel = viewModel;
		InitializeComponent();
		ViewModel.DbPasswordBox = DbPassword;
		ViewModel.DefaultDbPasswordBox = DefaultDbPassword;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ViewModel.DbPasswordBox = DbPassword;
		ViewModel.DefaultDbPasswordBox = DefaultDbPassword;
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
	}



}
