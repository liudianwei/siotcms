using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.ViewModels;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

using Button = Wpf.Ui.Controls.Button;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectManager : Window
{
	private readonly IEnumerable<ProjectInfoWrapper> infos;

	private readonly ISnackbarService snackbarService;

	public ProjectManager(IEnumerable<ProjectInfoWrapper> infos, ISnackbarService snackbarService)
	{
		this.infos = infos.ToList();
		foreach (ProjectInfoWrapper info in infos)
		{
			info.IsActionSelected = false;
		}
		InitializeComponent();
		((ItemsControl)(object)Dg).ItemsSource = this.infos;
		foreach (ProjectInfoWrapper info2 in this.infos)
		{
			info2.IsActionSelectedChanged += OnIsActionSelectedChanged;
		}
		((UIElement)(object)BtnBackup).IsEnabled = (((UIElement)(object)BtnClean).IsEnabled = (((UIElement)(object)BtnRestore).IsEnabled = false));
		this.snackbarService = snackbarService;
	}

	private void RemoveEventAndClose()
	{
		foreach (ProjectInfoWrapper info in infos)
		{
			info.IsActionSelectedChanged -= OnIsActionSelectedChanged;
		}
		Close();
	}

	private void OnIsActionSelectedChanged(object? sender, bool e)
	{
		if (e)
		{
			foreach (ProjectInfoWrapper info in infos)
			{
				if (info != sender)
				{
					info.IsActionSelected = false;
				}
			}
		}
		Button btnBackup = BtnBackup;
		Button btnClean = BtnClean;
		bool flag = (((UIElement)(object)BtnRestore).IsEnabled = infos.Any((ProjectInfoWrapper x) => x.IsActionSelected));
		bool isEnabled = (((UIElement)(object)btnClean).IsEnabled = flag);
		((UIElement)(object)btnBackup).IsEnabled = isEnabled;
	}

	private void Window_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)2) && e.LeftButton == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		RemoveEventAndClose();
	}

	private void ShowRing()
	{
		((DispatcherObject)this).Dispatcher.Invoke<Visibility>((Func<Visibility>)(() => ((UIElement)(object)ProcRing).Visibility = Visibility.Visible));
	}

	private void UnShowRing()
	{
		((DispatcherObject)this).Dispatcher.Invoke<Visibility>((Func<Visibility>)(() => ((UIElement)(object)ProcRing).Visibility = Visibility.Collapsed));
	}

	private async void BackupClick(object sender, RoutedEventArgs e)
	{
		ShowRing();
		try
		{
			ProjectInfoWrapper info = infos.FirstOrDefault((ProjectInfoWrapper x) => x.IsActionSelected);
			List<DataStore> dataStores = await GetDataStores();
			new ProjectActions(info.Info.Id, ProjectActionTypes.Backup, dataStores, snackbarService).ShowDialog();
		}
		finally
		{
			UnShowRing();
		}
	}

	private async void RestoreClick(object sender, RoutedEventArgs e)
	{
		ShowRing();
		try
		{
			ProjectInfoWrapper info = infos.FirstOrDefault((ProjectInfoWrapper x) => x.IsActionSelected);
			if (!ProjectDataApi.IsDataBaseCreated(info.Info.Id))
			{
				snackbarService.Show(LanguageManager.Instance.Root["Server:Message:MustCreatedDb", Array.Empty<object>()]);
				return;
			}
			await Task.Factory.StartNew(() => ProjectActions.Restore(info.Info.Id, isAll: true, new List<string>(0))).Unwrap();
		}
		finally
		{
			UnShowRing();
		}
	}

	private async void CleanClick(object sender, RoutedEventArgs e)
	{
		ShowRing();
		try
		{
			ProjectInfoWrapper info = infos.FirstOrDefault((ProjectInfoWrapper x) => x.IsActionSelected);
			List<DataStore> dataStores = await GetDataStores();
			new ProjectActions(info.Info.Id, ProjectActionTypes.Clean, dataStores, snackbarService).ShowDialog();
		}
		finally
		{
			UnShowRing();
		}
	}

	internal static async Task<List<DataStore>> GetDataStores()
	{
		return JsonSerializer.Deserialize<List<DataStore>>(await ProjectDataApi.GetListCore(), new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (!e.Handled)
		{
			e.Handled = true;
			MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
			e2.RoutedEvent = UIElement.MouseWheelEvent;
			e2.Source = sender;
			Sv.RaiseEvent(e2);
		}
	}

}
