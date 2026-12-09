using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using Ao.Lang.Runtime;
using CMS.HotPlug.Core.Models;

namespace CMS.Supervisor.Views.Windows;

public partial class PluginConfict : Window
{
	private int chooseIndex = -1;

	private RegistryHotPlugInfo info;

	public bool IsReplace { get; set; }

	public bool KeepHight { get; set; }

	public bool Break { get; set; }

	public PluginConfict(RegistryHotPlugInfo infos)
	{
		InitializeComponent();
		MulAction.Visibility = Visibility.Visible;
		info = infos;
		ProjectRun.Text = ((HotPlugInfo)infos).HotPlugName;
		SingleAction.Visibility = Visibility.Collapsed;
		SingleTag.Text = LanguageManager.Instance.Root["PluginConfict:Text2", Array.Empty<object>()];
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		IsReplace = true;
		Close();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Break = true;
		Close();
	}

	private void Grid_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void ChooseReplace(object sender, RoutedEventArgs e)
	{
		IsReplace = true;
		Close();
	}

	private void ChooseSkip(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Choose(object sender, RoutedEventArgs e)
	{
		KeepHight = true;
		Close();
	}
}
