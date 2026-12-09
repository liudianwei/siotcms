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

public partial class AboutPage : UiPage, INavigableView<AboutViewModel>
{

	public AboutViewModel ViewModel { get; }

	public AboutPage(AboutViewModel viewModel)
	{
		ViewModel = viewModel;
		InitializeComponent();
	}



}
