using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Quartz.Util;
using Wpf.Ui.Common;
using Wpf.Ui.Controls;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.Views.Windows;

public partial class ProjectActions : Window
{
	private readonly ProjectActionTypes type;

	private readonly string projectId;

	private readonly ISnackbarService snackbarService;

	public List<DataStore> Basic { get; }

	public List<DataStore> Runtime { get; }

	public List<DataStore> Plugins { get; }

	public ProjectActions(string projectId, ProjectActionTypes type, List<DataStore> dataStores, ISnackbarService snackbarService)
	{
		this.projectId = projectId;
		this.type = type;
		InitializeComponent();
		switch (type)
		{
		case ProjectActionTypes.Backup:
			WinTitle.Text = LanguageManager.Instance.Root["Project:DataSelect:Backup", Array.Empty<object>()];
			break;
		case ProjectActionTypes.Restore:
			WinTitle.Text = LanguageManager.Instance.Root["Project:DataSelect:Restore", Array.Empty<object>()];
			break;
		case ProjectActionTypes.Clean:
			WinTitle.Text = LanguageManager.Instance.Root["Project:DataSelect:Clean", Array.Empty<object>()];
			break;
		}
		foreach (IGrouping<DataTypes, DataStore> item in from x in dataStores
			group x by x.Types)
		{
			switch (item.Key)
			{
			case DataTypes.Basic:
				Basic = new List<DataStore>
				{
					new DataStore(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:Basic", Array.Empty<object>()])
					{
						Children = item.ToList()
					}
				};
				break;
			case DataTypes.Runtime:
				Runtime = new List<DataStore>
				{
					new DataStore(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:Runtime", Array.Empty<object>()])
					{
						Children = item.ToList()
					}
				};
				break;
			case DataTypes.Plugin:
				Plugins = new List<DataStore>
				{
					new DataStore(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:Plugin", Array.Empty<object>()])
					{
						Children = item.ToList()
					}
				};
				break;
			}
		}
		DataContext = this;
		this.snackbarService = snackbarService;
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	public static async Task<(bool success, string? error)> RestoreCore(string projectId, bool isAll, List<string> ids, string? fileName)
	{
		if (StringExtensions.IsNullOrWhiteSpace(fileName))
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "CMSPROJ|*.cmsbak"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				fileName = openFileDialog.FileName;
			}
		}
		if (!StringExtensions.IsNullOrWhiteSpace(fileName))
		{
			if (!ProjectDataApi.IsV213CmsBak(fileName))
			{
				return (success: false, error: LanguageManager.Instance.Root["Project:DataSelect:V213Msg", Array.Empty<object>()]);
			}
			try
			{
				RestoreMode restoreMode = (RestoreMode)1;
				using (FileStream fs = File.OpenRead(fileName))
				{
					ProjectInfo project = ApiService.ProjectService.GetProject(projectId);
					(string, bool) tuple = await ProjectDataApi.CheckEFCore((Stream)fs, project.Id);
					bool flag = bool.TryParse(tuple.Item1, out var result);
					if ((tuple.Item2 & flag) && !result)
					{
						bool isBreak = false;
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
						{
							//IL_0025: Unknown result type (might be due to invalid IL or missing references)
							ProjectRestoreModeWindow projectRestoreModeWindow = new ProjectRestoreModeWindow();
							if (projectRestoreModeWindow.ShowDialog() != true)
							{
								isBreak = true;
							}
							if (projectRestoreModeWindow.IsDatAndStruct)
							{
								restoreMode = (RestoreMode)0;
							}
						}));
						if (isBreak)
						{
							return (success: false, error: null);
						}
					}
					if (!flag)
					{
						return (success: false, error: tuple.Item1);
					}
				}
				ProjectDataApi.RestoreResult val = ProjectDataApi.RestoreCore(projectId, isAll, restoreMode, ids, fileName);
				if ((int)val.Type == 0)
				{
					return (success: true, error: null);
				}
				if ((int)val.Type == 3)
				{
					return (success: false, error: LanguageManager.Instance.Root["Project:DataSelect:ProjectNotFound", Array.Empty<object>()]);
				}
				if ((int)val.Type == 2)
				{
					return (success: false, error: LanguageManager.Instance.Root["Project:DataSelect:ProjectIsRunning", Array.Empty<object>()]);
				}
				if ((int)val.Type == 4 && val.ExitCode == 4)
				{
					return (success: false, error: LanguageManager.Instance.Root["Project:DataSelect:AnyTableRestoreSucceed", Array.Empty<object>()]);
				}
			}
			catch (Exception ex)
			{
				return (success: false, error: ex.Message);
			}
		}
		return (success: false, error: null);
	}

	public static async Task Restore(string projectId, bool isAll, List<string> ids)
	{
		(bool success, string? error) result = await RestoreCore(projectId, isAll, ids, null);
		ISnackbarService ss = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			if (!result.success)
			{
				if (!StringExtensions.IsNullOrWhiteSpace(result.error))
				{
					ss.Show(string.Empty, result.error, (SymbolRegular)62449);
				}
			}
			else
			{
				ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:RestoreSucceed", Array.Empty<object>()], (SymbolRegular)62627);
			}
		}));
	}

	private async void Ok(object sender, RoutedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke<Visibility>((Func<Visibility>)(() => ((UIElement)(object)ProcRing).Visibility = Visibility.Visible));
		bool isDbException = false;
		try
		{
			bool isAll = CBAll.IsChecked == true;
			await Task.Factory.StartNew((Func<Task>)(async () =>
			{
				ServerDatabaseConfig databaseConfig = AppDataRepositoryExtensions.GetServerStartOptions(ApiService.ServiceProvider.GetRequiredService<AppDataRepository>()).DatabaseConfig;
				if (!CheckHelper.TestDbConnect(ApiService.ServiceProvider.GetRequiredService<IConfiguration>(), new ServerDatabaseConfig
				{
					Type = databaseConfig.Type,
					Host = databaseConfig.Host,
					Port = databaseConfig.Port,
					User = databaseConfig.User,
					Password = databaseConfig.Password
				}, (ILogger)null))
				{
					isDbException = true;
					throw new Exception();
				}
				List<string> list = (from x in (Basic?.SelectMany((DataStore x) => x.GetSelected() ?? Array.Empty<DataStore>()) ?? Array.Empty<DataStore>()).Concat(Runtime.SelectMany((DataStore x) => x.GetSelected()) ?? Array.Empty<DataStore>()).Concat(Plugins?.SelectMany((DataStore x) => x.GetSelected()) ?? Array.Empty<DataStore>())
					select x.Id).Distinct().ToList();
				ISnackbarService ss = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
				if ((type == ProjectActionTypes.Backup || type == ProjectActionTypes.Restore) && !ProjectDataApi.IsDataBaseCreated(projectId))
				{
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						snackbarService.Show(LanguageManager.Instance.Root["Server:Message:MustCreatedDb", Array.Empty<object>()]);
					}));
				}
				else
				{
					switch (type)
					{
					case ProjectActionTypes.Backup:
					{
						ProjectDataApi.BackupResult val2 = ProjectDataApi.BackupCore(projectId, isAll, list, false);
						if ((int)val2.Type == 0)
						{
							SaveFileDialog saveFileDialog = new SaveFileDialog
							{
								Filter = "CMSPROJ|*.cmsbak"
							};
							if (saveFileDialog.ShowDialog() == true)
							{
								using (FileStream fileStream = File.Open(val2.FilePath, FileMode.Open))
								{
									using Stream destination = saveFileDialog.OpenFile();
									fileStream.CopyTo(destination);
								}
								((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:BackupSucceed", Array.Empty<object>()], (SymbolRegular)62449)));
							}
						}
						else if ((int)val2.Type == 3)
						{
							((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:ProjectNotFound", Array.Empty<object>()], (SymbolRegular)62449)));
						}
						else if ((int)val2.Type == 2)
						{
							((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:ProjectIsRunning", Array.Empty<object>()], (SymbolRegular)62449)));
						}
						break;
					}
					case ProjectActionTypes.Restore:
						await Restore(projectId, isAll, list);
						break;
					case ProjectActionTypes.Clean:
					{
						ProjectDataApi.CleanResult val = ProjectDataApi.CleanCore(projectId, isAll, list);
						if ((int)val.Type == 0)
						{
							((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:CleanSucceed", Array.Empty<object>()], (SymbolRegular)62627)));
						}
						else if ((int)val.Type == 2)
						{
							((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:ProjectNotFound", Array.Empty<object>()], (SymbolRegular)62449)));
						}
						else if ((int)val.Type == 1)
						{
							((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ss.Show(string.Empty, LanguageManager.Instance.Root["Project:DataSelect:ProjectIsRunning", Array.Empty<object>()], (SymbolRegular)62449)));
						}
						break;
					}
					}
				}
			}));
			Close();
		}
		catch (Exception)
		{
			if (isDbException)
			{
				((DispatcherObject)Application.Current).Dispatcher.Invoke<bool>((Func<bool>)(() => ApiService.ServiceProvider.GetRequiredService<ISnackbarService>().Show(string.Empty, LanguageManager.Instance.Root["Server:Message:DbConnectionFailed", Array.Empty<object>()])));
				return;
			}
			throw;
		}
		finally
		{
			((UIElement)(object)ProcRing).Visibility = Visibility.Collapsed;
		}
	}

	private void Cancel(object sender, RoutedEventArgs e)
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

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		SetCheck(check: true);
	}

	private void SetCheck(bool check)
	{
		if (Basic != null)
		{
			foreach (DataStore item in Basic)
			{
				item.IsSelected = check;
			}
		}
		if (Runtime != null)
		{
			foreach (DataStore item2 in Runtime)
			{
				item2.IsSelected = check;
			}
		}
		if (Plugins == null)
		{
			return;
		}
		foreach (DataStore plugin in Plugins)
		{
			plugin.IsSelected = check;
		}
	}

	private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		SetCheck(check: false);
	}
}
