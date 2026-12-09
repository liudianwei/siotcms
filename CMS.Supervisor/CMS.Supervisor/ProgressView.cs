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

namespace CMS.Supervisor;

public partial class ProgressView : UiWindow, INavigableView<ProgressViewModel>
{
	private Action onCancel;


	public ProgressViewModel ViewModel { get; }

	public ProgressView(ProgressViewModel viewModel, Action action)
	{
		ViewModel = viewModel;
		ViewModel.View = (Window?)(object)this;
		((FrameworkElement)this).DataContext = ViewModel;
		onCancel = action;
		InitializeComponent();
	}

	private void TitleBar_CloseClicked(object sender, RoutedEventArgs e)
	{
		onCancel?.Invoke();
		((Window)this).Close();
	}


}
