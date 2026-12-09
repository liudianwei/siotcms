using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Windows;

public partial class MultiScreenView : UiWindow, INavigableView<MultiScreenViewModel>
{

	public MultiScreenViewModel ViewModel { get; }

	public MultiScreenView(MultiScreenViewModel viewModel)
	{
		InitializeComponent();
		ViewModel = viewModel;
		viewModel.RequiredClose += ViewModel_RequiredClose;
		((FrameworkElement)this).DataContext = this;
	}

	private void ViewModel_RequiredClose(object? sender, EventArgs e)
	{
		((Window)this).Close();
	}

	private void TitleBar_CloseClicked(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
	}



}
