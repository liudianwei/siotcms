using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Windows;

public partial class ViewSelectView : UiWindow
{

	public bool Ok { get; set; }

	public ViewSelectView(ViewSelectViewModel viewModel)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = viewModel;
	}

	private void TitleBar_CloseClicked(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
		Ok = true;
	}


}
