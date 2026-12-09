using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using CMS.Supervisor.Views.Controls;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Pages;

public partial class SettingsPage : UiPage, INavigableView<SettingsViewModel>
{

	public SettingsViewModel ViewModel { get; }

	public SettingsPage(SettingsViewModel viewModel)
	{
		ViewModel = viewModel;
		ViewModel.NavigatedTo += OnViewModelNavigatedTo;
		InitializeComponent();
		Bm.Vm = new BackupManagerViewModel(ViewModel.IsVision, ViewModel.CanModify);
	}

	private void OnViewModelNavigatedTo()
	{
		Bm.Vm?.OnNavigatedTo();
	}

	private void PasswordChanged(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.Password = ((PasswordBox)sender).Password;
	}

	private void EnsurePasswordChanged(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.EnsurePassword = ((PasswordBox)sender).Password;
	}



}
