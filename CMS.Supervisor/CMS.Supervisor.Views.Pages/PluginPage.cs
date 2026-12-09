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

using DataGrid = Wpf.Ui.Controls.DataGrid;

namespace CMS.Supervisor.Views.Pages;

public partial class PluginPage : UiPage, INavigableView<PluginViewModel>
{

	public PluginViewModel ViewModel { get; }

	public PluginPage(PluginViewModel viewModel)
	{
		ViewModel = viewModel;
		InitializeComponent();
	}


}
