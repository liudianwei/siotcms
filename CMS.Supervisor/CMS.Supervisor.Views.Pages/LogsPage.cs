using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;

namespace CMS.Supervisor.Views.Pages;

public partial class LogsPage : UiPage, INavigableView<LogsViewModel>
{

	public LogsViewModel ViewModel { get; }

	public LogsPage(LogsViewModel viewModel)
	{
		ViewModel = viewModel;
		InitializeComponent();
	}

	private void CardAction_Click(object sender, RoutedEventArgs e)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "host", "logs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		Process.Start("explorer.exe", text);
	}


}
