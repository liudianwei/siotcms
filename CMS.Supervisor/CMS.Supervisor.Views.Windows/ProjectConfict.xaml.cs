using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectConfict : Window
{
	private int chooseIndex = -1;

	public List<ProjectInfo> Dups { get; }

	public List<ProjectInfo> Replaces { get; } = new List<ProjectInfo>();

	public bool Break { get; set; }

	public ProjectConfict(List<ProjectInfo> dups)
	{
		InitializeComponent();
		if (dups.Count == 1)
		{
			ProjectRun.Text = dups[0].Name;
			MulAction.Visibility = Visibility.Collapsed;
			SingleTag.Text = LanguageManager.Instance.Root["ProjectConfict:Text2", Array.Empty<object>()];
		}
		else
		{
			ProjectRun.Text = dups.Count.ToString();
			SingleAction.Visibility = Visibility.Collapsed;
			SingleTag.Text = LanguageManager.Instance.Root["ProjectConfict:Text3", Array.Empty<object>()];
		}
		Dups = dups;
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		Replaces.AddRange(Dups);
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

	private void Choose(object sender, RoutedEventArgs e)
	{
		SingleTag.Text = LanguageManager.Instance.Root["ProjectConfict:Text2", Array.Empty<object>()];
		Choosing.Visibility = Visibility.Visible;
		Grid singleAction = SingleAction;
		Visibility visibility = (MulAction.Visibility = Visibility.Collapsed);
		singleAction.Visibility = visibility;
		chooseIndex++;
		Renew();
	}

	private void ChooseSkip(object sender, RoutedEventArgs e)
	{
		chooseIndex++;
		Renew();
	}

	private void ChooseReplace(object sender, RoutedEventArgs e)
	{
		Replaces.Add(Dups[chooseIndex]);
		chooseIndex++;
		Renew();
	}

	private void Renew()
	{
		if (chooseIndex >= Dups.Count)
		{
			Close();
		}
		else
		{
			ProjectRun.Text = Dups[chooseIndex].Name;
		}
	}
}
