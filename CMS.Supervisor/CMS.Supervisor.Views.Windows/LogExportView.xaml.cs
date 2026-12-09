using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CMS.Supervisor.Services;
using CMS.Supervisor.ViewModels;

namespace CMS.Supervisor.Views.Windows;

public partial class LogExportView : Window
{
	private readonly LogExportViewModel _vm;

	public bool Confirmed => _vm.Confirmed;

	public DateTime StartDate => _vm.StartDate;

	public DateTime EndDate => _vm.EndDate;

	public LogExportOptions Options => _vm.ToOptions();

	public LogExportView(LogExportService logExportService)
	{
		InitializeComponent();
		_vm = new LogExportViewModel(logExportService);
		DataContext = _vm;
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await _vm.LoadSizesAsync();
		};
	}

	private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		DragMove();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		_vm.Confirmed = true;
		Close();
	}

	private void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void CardSoftware_Click(object sender, MouseButtonEventArgs e)
	{
		if (!IsClickOnCheckBox(e))
		{
			_vm.SoftwareLog = !_vm.SoftwareLog;
		}
	}

	private void CardCommunication_Click(object sender, MouseButtonEventArgs e)
	{
		if (!IsClickOnCheckBox(e))
		{
			_vm.CommunicationLog = !_vm.CommunicationLog;
		}
	}

	private void CardOs_Click(object sender, MouseButtonEventArgs e)
	{
		if (!IsClickOnCheckBox(e))
		{
			_vm.OsLog = !_vm.OsLog;
		}
	}

	private void CardDatabase_Click(object sender, MouseButtonEventArgs e)
	{
		if (!IsClickOnCheckBox(e))
		{
			_vm.DatabaseLog = !_vm.DatabaseLog;
		}
	}

	private static bool IsClickOnCheckBox(MouseButtonEventArgs e)
	{
		object originalSource = e.OriginalSource;
		for (DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null); val != null; val = VisualTreeHelper.GetParent(val))
		{
			if (val is CheckBox)
			{
				return true;
			}
		}
		return false;
	}
}
