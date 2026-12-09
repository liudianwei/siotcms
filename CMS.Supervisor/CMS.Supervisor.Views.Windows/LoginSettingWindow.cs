using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Controls;

using TextBox = Wpf.Ui.Controls.TextBox;
using Button = Wpf.Ui.Controls.Button;

namespace CMS.Supervisor.Views.Windows;

public partial class LoginSettingWindow : UiWindow
{
	private readonly LoginSettingViewModel vm;


	public LoginSettingWindow(LoginSettingViewModel vm)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = (this.vm = vm);
		vm.Close += Vm_Close;
		((TextBox)(object)Tbx).Text = vm.LogoutMinute?.ToString();
	}

	private void Vm_Close()
	{
		((Window)this).Close();
	}

	private void TitleClose(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		int result;
		if (string.IsNullOrEmpty(((TextBox)(object)Tbx).Text))
		{
			vm.LogoutMinute = null;
		}
		else if (int.TryParse(((TextBox)(object)Tbx).Text, out result) && result > 0)
		{
			vm.LogoutMinute = result;
		}
		else
		{
			((TextBox)(object)Tbx).Text = null;
		}
	}


}
