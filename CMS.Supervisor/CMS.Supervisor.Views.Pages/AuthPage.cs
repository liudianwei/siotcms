using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Pages;

public partial class AuthPage : UiPage, INavigableView<AuthViewModel>
{

	public AuthViewModel ViewModel { get; }

	public AuthPage(AuthViewModel viewModel)
	{
		ViewModel = viewModel;
		InitializeComponent();
	}



}
