using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using CMS.Supervisor.ViewModels;
using Microsoft.Win32;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectExportView : Window
{
	private IList<ProjectInfoWrapper> infos;

	public ProjectExportView(IList<ProjectInfoWrapper> selectedInfos)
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
		OpenFolderDialog openFolderDialog = new OpenFolderDialog();
		if (openFolderDialog.ShowDialog() != true)
		{
			return;
		}
		foreach (ProjectInfoWrapper info in infos)
		{
			string path = Path.Combine(openFolderDialog.FolderName, Path.GetFileName(info.Info.Path));
			using FileStream fileStream = File.Open(info.Info.Path, FileMode.Open);
			using FileStream destination = File.Open(path, FileMode.Create);
			fileStream.CopyTo(destination);
		}
		Close();
	}
}
