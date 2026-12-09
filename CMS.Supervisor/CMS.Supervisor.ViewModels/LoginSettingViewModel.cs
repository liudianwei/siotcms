using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;

namespace CMS.Supervisor.ViewModels;

public class LoginSettingViewModel : ObservableObject
{
	public record LogoutTypeEntity(LogoutTypes Type, string Descript)
	{
		[CompilerGenerated]
		public void Deconstruct(out LogoutTypes Type, out string Descript)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected I4, but got Unknown
			Type = (LogoutTypes)(int)this.Type;
			Descript = this.Descript;
		}
	}

	private readonly SettingsService mulitiScreenService;

	[ObservableProperty]
	private ViewNode? selectedNode;

	[ObservableProperty]
	private LogoutTypeEntity? selectedType;

	[ObservableProperty]
	private Visibility viewVisibility;

	[ObservableProperty]
	private SettingModel settingModel;

	[ObservableProperty]
	private double? logoutMinute = 0.0;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? saveCommand;

	public List<ViewNode> ViewNodes { get; }

	public List<LogoutTypeEntity> LogoutTypeEntities { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public ViewNode? SelectedNode
	{
		get
		{
			return selectedNode;
		}
		set
		{
			if (!EqualityComparer<ViewNode>.Default.Equals(selectedNode, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedNode);
				selectedNode = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedNode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public LogoutTypeEntity? SelectedType
	{
		get
		{
			return selectedType;
		}
		set
		{
			if (!EqualityComparer<LogoutTypeEntity>.Default.Equals(selectedType, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedType);
				selectedType = value;
				OnSelectedTypeChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedType);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ViewVisibility
	{
		get
		{
			return viewVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(viewVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ViewVisibility);
				viewVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ViewVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public SettingModel SettingModel
	{
		get
		{
			return settingModel;
		}
		[MemberNotNull("settingModel")]
		set
		{
			if (!EqualityComparer<SettingModel>.Default.Equals(settingModel, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SettingModel);
				settingModel = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SettingModel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double? LogoutMinute
	{
		get
		{
			return logoutMinute;
		}
		set
		{
			if (!EqualityComparer<double?>.Default.Equals(logoutMinute, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LogoutMinute);
				logoutMinute = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LogoutMinute);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand SaveCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = saveCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Save);
				RelayCommand val2 = val;
				saveCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event Action? Close;

	public LoginSettingViewModel(SettingsService mulitiScreenService)
	{
		this.mulitiScreenService = mulitiScreenService;
		LogoutTypeEntities = new List<LogoutTypeEntity>
		{
			new LogoutTypeEntity((LogoutTypes)0, LanguageManager.Instance.Root["LoginSettings:LogoutTypes:GoHome", Array.Empty<object>()]),
			new LogoutTypeEntity((LogoutTypes)1, LanguageManager.Instance.Root["LoginSettings:LogoutTypes:Stop", Array.Empty<object>()]),
			new LogoutTypeEntity((LogoutTypes)2, LanguageManager.Instance.Root["LoginSettings:LogoutTypes:Jmp", Array.Empty<object>()])
		};
		ViewNodes = mulitiScreenService.ReadViewNodesAsync().Result;
		SettingModel = mulitiScreenService.GetAll();
		if (SettingModel.LoginSettings != null)
		{
			LogoutMinute = SettingModel.LoginSettings.LogoutMinutes;
			SelectedType = LogoutTypeEntities.FirstOrDefault((LogoutTypeEntity x) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				return x.Type == SettingModel.LoginSettings.LogoutTypes;
			}) ?? LogoutTypeEntities[0];
			SelectedNode = ViewNodes.FirstOrDefault((ViewNode x) => x.Id == SettingModel.LoginSettings.LogoutView);
		}
		else
		{
			SelectedType = LogoutTypeEntities[0];
		}
	}

	[RelayCommand]
	private void Save()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		SettingModel val = SettingModel;
		LoginSettings val2 = new LoginSettings
		{
			LogoutMinutes = LogoutMinute
		};
		LogoutTypeEntity? logoutTypeEntity = SelectedType;
		val2.LogoutTypes = (LogoutTypes)(((object)logoutTypeEntity != null) ? ((int)logoutTypeEntity.Type) : 0);
		ViewNode? val3 = SelectedNode;
		val2.LogoutView = ((val3 != null) ? new int?(val3.Id) : ((int?)null));
		val.LoginSettings = val2;
		mulitiScreenService.SetAll(SettingModel);
		Close?.Invoke();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnSelectedTypeChanged(LogoutTypeEntity? value)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (value != null && (int)value.Type == 2)
		{
			ViewVisibility = Visibility.Visible;
		}
		else
		{
			ViewVisibility = Visibility.Collapsed;
		}
	}
}
