using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;

namespace CMS.Supervisor.Views.Windows;

public partial class TimerSettingView : Window
{
	internal TimerSettingViewModel Vm { get; }

	public TimerSettingView(TimerBackup backup)
	{
		Vm = new TimerSettingViewModel(backup);
		DataContext = Vm;
		Vm.RequestClose += Vm_RequestClose;
		Vm.HeigthChanged += OnHeigthChanged;
		Vm.WidthChanged += Vm_WidthChanged;
		InitializeComponent();
		Height = Vm.WindowHeight;
		Width = Vm.WindowHeight;
		Tp.Update(backup.StartTime);
	}

	private void Vm_WidthChanged(double obj)
	{
		Width = obj;
	}

	private void OnHeigthChanged(double obj)
	{
		Height = obj;
	}

	private void Vm_RequestClose(bool obj)
	{
		DialogResult = obj;
		Close();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void Tp_TimeChanged(TimeSpan obj)
	{
		Vm.StartTime = obj;
	}

}
