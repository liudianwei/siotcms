using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.ProcessRunners;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Supervisor.ViewModels;

public class MultiScreenViewModel : ObservableObject
{
	[ObservableProperty]
	private MulityScreenTypes screenType;

	[ObservableProperty]
	private ContentTypeSelectItem? mainContentType;

	[ObservableProperty]
	private ContentTypeSelectItem? diyContentType;

	[ObservableProperty]
	private DIYItem? selectedItem;

	private ScreenSetting? ScreenSetting;

	private readonly SettingsService mulitiScreenService;

	private readonly IServiceScopeFactory serviceScopeFactory;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand? okCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? addDIYCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand<MulityScreenTypes>? setTypeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? screenIdentityCommand;

	public ObservableCollection<DIYItem> DIYItems { get; }

	public ObservableCollection<ContentTypeSelectItem> ContentTypeSelects { get; }

	public ObservableCollection<ViewItem> Views { get; }

	public ObservableCollection<ViewNode> Nodes { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public MulityScreenTypes ScreenType
	{
		get
		{
			return screenType;
		}
		set
		{
			if (!EqualityComparer<MulityScreenTypes>.Default.Equals(screenType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ScreenType);
				screenType = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ScreenType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ContentTypeSelectItem? MainContentType
	{
		get
		{
			return mainContentType;
		}
		set
		{
			if (!EqualityComparer<ContentTypeSelectItem>.Default.Equals(mainContentType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MainContentType);
				mainContentType = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MainContentType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ContentTypeSelectItem? DiyContentType
	{
		get
		{
			return diyContentType;
		}
		set
		{
			if (!EqualityComparer<ContentTypeSelectItem>.Default.Equals(diyContentType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DiyContentType);
				diyContentType = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DiyContentType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public DIYItem? SelectedItem
	{
		get
		{
			return selectedItem;
		}
		set
		{
			if (!EqualityComparer<DIYItem>.Default.Equals(selectedItem, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedItem);
				selectedItem = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedItem);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand OkCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = okCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)Ok);
				AsyncRelayCommand val2 = val;
				okCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand AddDIYCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = addDIYCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)AddDIY);
				RelayCommand val2 = val;
				addDIYCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<MulityScreenTypes> SetTypeCommand => (IRelayCommand<MulityScreenTypes>)(object)(setTypeCommand ?? (setTypeCommand = new RelayCommand<MulityScreenTypes>((Action<MulityScreenTypes>)SetType)));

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
	public IRelayCommand ScreenIdentityCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = screenIdentityCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)ScreenIdentity);
				RelayCommand val2 = val;
				screenIdentityCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event EventHandler? RequiredClose;

	public MultiScreenViewModel(SettingsService mulitiScreenService, IServiceScopeFactory serviceScopeFactory)
	{
		this.mulitiScreenService = mulitiScreenService;
		ContentTypeSelects = new ObservableCollection<ContentTypeSelectItem>
		{
			new ContentTypeSelectItem(LangBindExtensions.CreateLangBox(LanguageManager.Instance, "MultiScreen:Contents:Auto", (object[])null, (string)null, (string)null, false), ScreenContentTypes.Auto),
			new ContentTypeSelectItem(LangBindExtensions.CreateLangBox(LanguageManager.Instance, "MultiScreen:Contents:Raw", (object[])null, (string)null, (string)null, false), ScreenContentTypes.Raw),
			new ContentTypeSelectItem(LangBindExtensions.CreateLangBox(LanguageManager.Instance, "MultiScreen:Contents:Width", (object[])null, (string)null, (string)null, false), ScreenContentTypes.Width),
			new ContentTypeSelectItem(LangBindExtensions.CreateLangBox(LanguageManager.Instance, "MultiScreen:Contents:Height", (object[])null, (string)null, (string)null, false), ScreenContentTypes.Height)
		};
		Views = new ObservableCollection<ViewItem>();
		MainContentType = ContentTypeSelects[0];
		DiyContentType = ContentTypeSelects[0];
		DIYItems = new ObservableCollection<DIYItem>();
		Nodes = new ObservableCollection<ViewNode>();
		for (int i = 0; i < Screen.AllScreens.Length; i++)
		{
			Views.Add(new ViewItem(i + 1, Screen.AllScreens[i].DeviceName, DIYItems));
		}
		InitAsync().GetAwaiter().GetResult();
		this.serviceScopeFactory = serviceScopeFactory;
	}

	private async Task InitAsync()
	{
		ScreenSetting = mulitiScreenService.ReadSetting();
		foreach (ViewNode item3 in await mulitiScreenService.ReadViewNodesAsync())
		{
			Nodes.Add(item3);
		}
		if (ScreenSetting == null)
		{
			ScreenSetting = new ScreenSetting();
		}
		switch (ScreenSetting.Type)
		{
		case "homeScreen":
			ScreenType = MulityScreenTypes.OnlyMain;
			break;
		case "allScreen":
			ScreenType = MulityScreenTypes.FullExt;
			break;
		case "customScreen":
			ScreenType = MulityScreenTypes.DIY;
			break;
		}
		MainContentType = GetMode(ScreenSetting.HomeScreen.Mode);
		DiyContentType = GetMode(ScreenSetting.AllScreen.Mode);
		foreach (ScreenCustomScreenItem item in ScreenSetting.CustomScreen)
		{
			DIYItem dIYItem = new DIYItem(ContentTypeSelects, Views, Nodes, DIYItems)
			{
				DisplayView = item.PageId?.ToString(),
				SelectedContentType = GetMode(item.Mode)
			};
			foreach (ViewItem item4 in Views.Where((ViewItem x) => item.Screens.Contains(x.Id)))
			{
				ViewItem item2 = new ViewItem(item4, DIYItems)
				{
					DIYItem = dIYItem
				};
				dIYItem.SelectViews.Add(item2);
			}
			dIYItem.Node = Nodes.FirstOrDefault((ViewNode x) => x.Id == item.PageId);
			DIYItems.Add(dIYItem);
		}
	}

	private string GetMode(ContentTypeSelectItem item)
	{
		return item.ScreenContentType switch
		{
			ScreenContentTypes.Auto => "auto", 
			ScreenContentTypes.Raw => "default", 
			ScreenContentTypes.Width => "width", 
			ScreenContentTypes.Height => "height", 
			_ => "auto", 
		};
	}

	private ContentTypeSelectItem GetMode(string mode)
	{
		return mode switch
		{
			"auto" => ContentTypeSelects.First((ContentTypeSelectItem x) => x.ScreenContentType == ScreenContentTypes.Auto), 
			"default" => ContentTypeSelects.First((ContentTypeSelectItem x) => x.ScreenContentType == ScreenContentTypes.Raw), 
			"width" => ContentTypeSelects.First((ContentTypeSelectItem x) => x.ScreenContentType == ScreenContentTypes.Width), 
			"height" => ContentTypeSelects.First((ContentTypeSelectItem x) => x.ScreenContentType == ScreenContentTypes.Height), 
			_ => ContentTypeSelects[0], 
		};
	}

	[RelayCommand]
	public async Task Ok()
	{
		if (ScreenType == MulityScreenTypes.DIY && (DIYItems.Count == 0 || DIYItems.Any((DIYItem x) => x.SelectViews.Count == 0)))
		{
			MessageBox.Show(LanguageManager.Instance.Root["MultiScreen:Message:DIYError", Array.Empty<object>()]);
			return;
		}
		switch (ScreenType)
		{
		case MulityScreenTypes.OnlyMain:
			ScreenSetting.Type = "homeScreen";
			break;
		case MulityScreenTypes.FullExt:
			ScreenSetting.Type = "allScreen";
			break;
		case MulityScreenTypes.DIY:
			ScreenSetting.Type = "customScreen";
			break;
		}
		ScreenSetting.AllScreen.Mode = GetMode(DiyContentType);
		ScreenSetting.HomeScreen.Mode = GetMode(MainContentType);
		ScreenSetting.CustomScreen.Clear();
		int num = 0;
		foreach (DIYItem dIYItem in DIYItems)
		{
			ScreenCustomScreenItem val = new ScreenCustomScreenItem();
			val.Screens = dIYItem.SelectViews.Select((ViewItem x) => x.Id).ToList();
			val.Mode = GetMode(dIYItem.SelectedContentType);
			val.PageId = dIYItem.PageId;
			val.Id = "id_" + num;
			ScreenSetting.CustomScreen.Add(val);
			num++;
		}
		mulitiScreenService.Save(ScreenSetting);
		RequiredClose?.Invoke(this, EventArgs.Empty);
	}

	[RelayCommand]
	public void AddDIY()
	{
		DIYItems.Add(new DIYItem(ContentTypeSelects, Views, Nodes, DIYItems));
	}

	[RelayCommand]
	public void SetType(MulityScreenTypes screenType)
	{
		ScreenType = screenType;
	}

	[RelayCommand]
	public void Delete()
	{
		if (SelectedItem != null)
		{
			DIYItems.Remove(SelectedItem);
		}
	}

	[RelayCommand]
	public void ScreenIdentity()
	{
		using IServiceScope serviceScope = serviceScopeFactory.CreateScope();
		ClientProcessRunner requiredService = serviceScope.ServiceProvider.GetRequiredService<ClientProcessRunner>();
		requiredService.IsScreenIdentity = true;
		try
		{
			ServerStartOptions serverStartOptions = AppDataRepositoryExtensions.GetServerStartOptions(serviceScope.ServiceProvider.GetRequiredService<AppDataRepository>());
			requiredService.SetStartInfo(serverStartOptions, (SettingModel)null);
			((ProcessRunner)requiredService).Start(false);
		}
		finally
		{
			requiredService.IsScreenIdentity = false;
		}
	}
}
