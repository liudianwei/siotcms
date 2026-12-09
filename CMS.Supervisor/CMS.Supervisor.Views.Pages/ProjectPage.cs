using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.ViewModels;
using CMS.Supervisor.Views.Windows;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

using Button = Wpf.Ui.Controls.Button;

namespace CMS.Supervisor.Views.Pages;

public partial class ProjectPage : UiPage, INavigableView<ProjectViewModel>
{
	private bool isNotify;


	public ProjectViewModel ViewModel { get; }

	public ProjectPage(ProjectViewModel viewModel)
	{
		ViewModel = viewModel;
		((FrameworkElement)this).DataContext = this;
		viewModel.Updated += ViewModel_Updated;
		viewModel.AllSelectedChanged += ViewModel_AllSelectedChanged;
		InitializeComponent();
	}

	private void ViewModel_AllSelectedChanged(bool obj)
	{
		isNotify = true;
		cbAll.IsChecked = obj;
	}

	private void ViewModel_Updated()
	{
		((FrameworkElement)this).DataContext = null;
		((FrameworkElement)this).DataContext = this;
	}

	private void cbAll_Checked(object sender, RoutedEventArgs e)
	{
		ViewModel.IsAllSelected = cbAll.IsChecked == true;
		isNotify = false;
	}

	private void cbAll_Unchecked(object sender, RoutedEventArgs e)
	{
		if (!isNotify)
		{
			foreach (ProjectInfoWrapper projectInfo in ViewModel.ProjectInfos)
			{
				projectInfo.IsSelected = false;
			}
		}
		isNotify = false;
	}

	private async void BackupClick(object sender, RoutedEventArgs e)
	{
		ISnackbarService snackbarService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		ProjectInfoWrapper info = ViewModel.ProjectInfos.FirstOrDefault((ProjectInfoWrapper x) => x.IsSelected);
		List<DataStore> dataStores = await ProjectManager.GetDataStores();
		new ProjectActions(info.Info.Id, ProjectActionTypes.Backup, dataStores, snackbarService).ShowDialog();
	}

	private async void RestoreClick(object sender, RoutedEventArgs e)
	{
		((UIElement)(object)Loading).Visibility = Visibility.Visible;
		try
		{
			ISnackbarService requiredService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
			ProjectInfoWrapper info = ViewModel.ProjectInfos.FirstOrDefault((ProjectInfoWrapper x) => x.IsSelected);
			if (!ProjectDataApi.IsDataBaseCreated(info.Info.Id))
			{
				requiredService.Show(LanguageManager.Instance.Root["Server:Message:MustCreatedDb", Array.Empty<object>()]);
				return;
			}
			await Task.Factory.StartNew(() => ProjectActions.Restore(info.Info.Id, isAll: true, new List<string>(0))).Unwrap();
		}
		finally
		{
			((DispatcherObject)this).Dispatcher.Invoke<Visibility>((Func<Visibility>)(() => ((UIElement)(object)Loading).Visibility = Visibility.Collapsed));
		}
	}

	private async void CleanClick(object sender, RoutedEventArgs e)
	{
		ISnackbarService snackbarService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		ProjectInfoWrapper info = ViewModel.ProjectInfos.FirstOrDefault((ProjectInfoWrapper x) => x.IsSelected);
		List<DataStore> dataStores = await ProjectManager.GetDataStores();
		new ProjectActions(info.Info.Id, ProjectActionTypes.Clean, dataStores, snackbarService).ShowDialog();
	}



}
