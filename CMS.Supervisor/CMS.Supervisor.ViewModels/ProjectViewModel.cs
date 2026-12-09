using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Supervisor.Api;
using CMS.Supervisor.Api.Models;
using CMS.Supervisor.Models;
using CMS.Supervisor.Utils;
using CMS.Supervisor.Views.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Wpf.Ui.Common.Interfaces;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

public class ProjectViewModel : ObservableObject, INavigationAware
{
	private readonly ISnackbarService _snackbarService;

	[ObservableProperty]
	private List<ProjectInfoWrapper>? projectInfos;

	[ObservableProperty]
	private ProjectInfoWrapper? currentProjectInfo;

	[ObservableProperty]
	private bool projectActionEnable;

	[ObservableProperty]
	private bool projectSetCurrentEnable;

	[ObservableProperty]
	private bool backupOperatorEnable;

	[ObservableProperty]
	private string? databaseSize;

	[ObservableProperty]
	private DatabaseSizeInfo? sizeInfo;

	[ObservableProperty]
	private double usedWidth;

	[ObservableProperty]
	private bool isAllSelected;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? setCurrentCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? exportCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? importCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? queryStorageCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? goProjectStorageManagerCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public List<ProjectInfoWrapper>? ProjectInfos
	{
		get
		{
			return projectInfos;
		}
		set
		{
			if (!EqualityComparer<List<ProjectInfoWrapper>>.Default.Equals(projectInfos, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProjectInfos);
				projectInfos = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProjectInfos);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ProjectInfoWrapper? CurrentProjectInfo
	{
		get
		{
			return currentProjectInfo;
		}
		set
		{
			if (!EqualityComparer<ProjectInfoWrapper>.Default.Equals(currentProjectInfo, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentProjectInfo);
				currentProjectInfo = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentProjectInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ProjectActionEnable
	{
		get
		{
			return projectActionEnable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(projectActionEnable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProjectActionEnable);
				projectActionEnable = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProjectActionEnable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ProjectSetCurrentEnable
	{
		get
		{
			return projectSetCurrentEnable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(projectSetCurrentEnable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProjectSetCurrentEnable);
				projectSetCurrentEnable = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProjectSetCurrentEnable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool BackupOperatorEnable
	{
		get
		{
			return backupOperatorEnable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(backupOperatorEnable, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.BackupOperatorEnable);
				backupOperatorEnable = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.BackupOperatorEnable);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string? DatabaseSize
	{
		get
		{
			return databaseSize;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(databaseSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DatabaseSize);
				databaseSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DatabaseSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public DatabaseSizeInfo? SizeInfo
	{
		get
		{
			return sizeInfo;
		}
		set
		{
			if (!EqualityComparer<DatabaseSizeInfo>.Default.Equals(sizeInfo, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SizeInfo);
				sizeInfo = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SizeInfo);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double UsedWidth
	{
		get
		{
			return usedWidth;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(usedWidth, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UsedWidth);
				usedWidth = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UsedWidth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAllSelected
	{
		get
		{
			return isAllSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isAllSelected, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAllSelected);
				isAllSelected = value;
				OnIsAllSelectedChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAllSelected);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SetCurrentCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = setCurrentCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)SetCurrent);
				RelayCommand val2 = val;
				setCurrentCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ExportCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = exportCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Export);
				RelayCommand val2 = val;
				exportCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ImportCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = importCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Import);
				RelayCommand val2 = val;
				importCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DeleteCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = deleteCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Delete);
				RelayCommand val2 = val;
				deleteCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand QueryStorageCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = queryStorageCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)QueryStorage);
				RelayCommand val2 = val;
				queryStorageCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand GoProjectStorageManagerCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = goProjectStorageManagerCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)GoProjectStorageManager);
				RelayCommand val2 = val;
				goProjectStorageManagerCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event Action? Updated;

	public event Action<bool>? AllSelectedChanged;

	public ProjectViewModel(ISnackbarService snackbarService)
	{
		_snackbarService = snackbarService;
	}

	public void OnNavigatedFrom()
	{
	}

	private void Update()
	{
		Task.Factory.StartNew((Func<Task>)UpdateCore);
	}

	private async Task UpdateCore()
	{
		List<string> selectsId = new List<string>();
		if (ProjectInfos != null)
		{
			foreach (ProjectInfoWrapper projectInfo in ProjectInfos)
			{
				if (projectInfo.IsSelected)
				{
					selectsId.Add(projectInfo.Info.Id);
				}
				projectInfo.IsSelectedChanged -= OnIsSelectedChanged;
			}
		}
		DatabaseSizeInfo size = null;
		try
		{
			size = await ProjectDataApi.GetDatabaseSizeInfos((IEnumerable<string>)ApiService.ProjectService.Projects.Keys);
			DatabaseSize = FileUtilHelper.FormatBytes(size.Total);
			if (!size.Free.HasValue && size.Free != 0)
			{
				UsedWidth = 600.0;
			}
			else
			{
				UsedWidth = (double)size.Total / (double)size.Free.Value * 600.0;
			}
		}
		catch (Exception ex)
		{
			ApiService.ServiceProvider.GetRequiredService<ILogger<ProjectViewModel>>().LogError(ex.ToString());
		}
		ProjectInfos = ApiService.ProjectService.ProjectInfos.Select((ProjectInfo x) =>
		{
			string projectUsed = string.Empty;
			DatabaseSizeInfo val = size;
			DatabaseSizeInfoItem val2 = ((val == null) ? null : val.Items?.FirstOrDefault((DatabaseSizeInfoItem val3) => val3.ProjectId == val3.ProjectId));
			if (val2 != null)
			{
				projectUsed = FileUtilHelper.FormatBytes(val2.Size);
			}
			return new ProjectInfoWrapper(x, projectUsed);
		}).ToList();
		foreach (ProjectInfoWrapper projectInfo2 in ProjectInfos)
		{
			if (selectsId.Contains(projectInfo2.Info.Id))
			{
				projectInfo2.IsSelected = true;
			}
		}
		foreach (ProjectInfoWrapper projectInfo3 in ProjectInfos)
		{
			projectInfo3.IsSelectedChanged += OnIsSelectedChanged;
		}
		Updated?.Invoke();
	}

	private void OnIsSelectedChanged(object? sender, bool e)
	{
		ProjectSetCurrentEnable = Enumerable.Count(ProjectInfos, (ProjectInfoWrapper x) => x.IsSelected) == 1 && ProjectInfos.First((ProjectInfoWrapper x) => x.IsSelected).Info != ApiService.ProjectService.CurrentProject;
		BackupOperatorEnable = Enumerable.Count(ProjectInfos, (ProjectInfoWrapper x) => x.IsSelected) == 1;
		ProjectActionEnable = ProjectInfos.Any((ProjectInfoWrapper x) => x.IsSelected);
		if (ProjectInfos.All((ProjectInfoWrapper x) => x.IsSelected) && !IsAllSelected)
		{
			IsAllSelected = true;
		}
		if (ProjectInfos.Any((ProjectInfoWrapper x) => !x.IsSelected) && IsAllSelected)
		{
			IsAllSelected = false;
		}
	}

	[RelayCommand]
	private void SetCurrent()
	{
		if (ApiService.ProcessService.Running)
		{
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Project:Tips:Running", Array.Empty<object>()]);
			return;
		}
		ProjectInfoWrapper projectInfoWrapper = ProjectInfos?.FirstOrDefault((ProjectInfoWrapper x) => x.IsSelected);
		if (projectInfoWrapper != null)
		{
			ApiService.ProjectService.SetCurrentProject(projectInfoWrapper.Info.Id);
		}
		Update();
	}

	[RelayCommand]
	private void Export()
	{
		if (ProjectInfos != null)
		{
			new ProjectExportView(ProjectInfos.Where((ProjectInfoWrapper x) => x.IsSelected).ToList()).ShowDialog();
			Update();
		}
	}

	[RelayCommand]
	private void Import()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "CMSPROJ|*.cmsproj",
			Multiselect = true
		};
		if (openFileDialog.ShowDialog() == true)
		{
			try
			{
				string path = Path.Combine(AppContext.BaseDirectory, "temps");
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				List<ProjectInfo> list = new List<ProjectInfo>();
				List<ProjectInfo> list2 = new List<ProjectInfo>();
				string[] fileNames = openFileDialog.FileNames;
				foreach (string text in fileNames)
				{
					if (Path.GetExtension(text) != ".cmsproj")
					{
						string text2 = LanguageManager.Instance.Root["Project:Upload:NoSupportFile", Array.Empty<object>()] + Path.GetFileName(text);
						_snackbarService.Show(text2);
						return;
					}
					ProjectInfo fileInfo = SQLiteProjectReader.ReadInfo(text);
					if (string.IsNullOrEmpty(fileInfo.Id))
					{
						string text3 = LanguageManager.Instance.Root["Project:Upload:NoSupportProjectFile", Array.Empty<object>()];
						_snackbarService.Show(text3);
						return;
					}
					if (ApiService.ProjectService.ProjectInfos.Any((ProjectInfo x) => x.Id != fileInfo.Id && x.Name == fileInfo.Name))
					{
						string text4 = LanguageManager.Instance.Root["Project:Upload:ProjectIdUsed", Array.Empty<object>()];
						_snackbarService.Show(text4);
						return;
					}
					ProjectInfo project = ApiService.ProjectService.GetProject(fileInfo.Id);
					if (project != null)
					{
						if (project.IsCurrent && ApiService.ProcessService.Running)
						{
							string text5 = LanguageManager.Instance.Root["Project:Upload:ServiceRunning", Array.Empty<object>()];
							_snackbarService.Show(text5);
							return;
						}
						list2.Add(fileInfo);
					}
					else
					{
						list.Add(fileInfo);
					}
				}
				if (list2.Count != 0)
				{
					ProjectConfict projectConfict = new ProjectConfict(list2);
					projectConfict.ShowDialog();
					if (projectConfict.Break)
					{
						Update();
						return;
					}
					list.AddRange(projectConfict.Replaces);
				}
				foreach (ProjectInfo item in list)
				{
					ApiService.ProjectService.AddProject(item.Name, item);
				}
				_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["ProjectData:ImportSucceed", Array.Empty<object>()]);
			}
			catch (Exception ex)
			{
				_snackbarService.Show(string.Empty, ex.Message);
			}
		}
		Update();
	}

	[RelayCommand]
	private void Delete()
	{
		if (ProjectInfos == null || ProjectInfos.Count == 0)
		{
			return;
		}
		if (ProjectInfos.Any((ProjectInfoWrapper x) => x.IsSelected && x.Info.IsCurrent) && ApiService.ProcessService.Running)
		{
			_snackbarService.Show(string.Empty, LanguageManager.Instance.Root["Project:Tips:Running", Array.Empty<object>()]);
			return;
		}
		new ProjectDeleteView(ProjectInfos.Where((ProjectInfoWrapper x) => x.IsSelected).ToList()).ShowDialog();
		Update();
	}

	[RelayCommand]
	private void QueryStorage()
	{
		Update();
	}

	[RelayCommand]
	private void GoProjectStorageManager()
	{
		if (ProjectInfos != null)
		{
			new ProjectManager(ProjectInfos, _snackbarService).Show();
		}
	}

	public void OnNavigatedTo()
	{
		Update();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsAllSelectedChanged(bool value)
	{
		if ((ProjectInfos != null) & value)
		{
			foreach (ProjectInfoWrapper projectInfo in ProjectInfos)
			{
				projectInfo.IsSelected = value;
			}
		}
		AllSelectedChanged?.Invoke(value);
	}
}
