using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using CMS.Supervisor.Api;
using CMS.Supervisor.ViewModels;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectDeleteView : Window
{
	private IList<ProjectInfoWrapper> infos;

	public ProjectDeleteView(IList<ProjectInfoWrapper> selectedInfos)
	{
		infos = selectedInfos;
		InitializeComponent();
	}

	private void Cancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Ok(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = AlsoDeleteData.IsChecked == true;
		foreach (ProjectInfoWrapper info in infos)
		{
			ProjectApi.DeleteProjectCore(info.Info.Id, (bool?)valueOrDefault);
		}
		Close();
	}
}
