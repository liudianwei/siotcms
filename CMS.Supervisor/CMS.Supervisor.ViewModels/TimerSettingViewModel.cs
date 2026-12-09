using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using Ao.Lang.Runtime;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.ViewModels;

internal class TimerSettingViewModel : ObservableObject
{
	internal class NameValue : ObservableObject, IDisposable
	{
		private readonly ILangStrBox strBox;

		[ObservableProperty]
		private string name;

		[ObservableProperty]
		private bool isSelected;

		public int Value { get; }

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
		[ExcludeFromCodeCoverage]
		public string Name
		{
			get
			{
				return name;
			}
			[MemberNotNull("name")]
			set
			{
				if (!EqualityComparer<string>.Default.Equals(name, value))
				{
					this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Name);
					name = value;
					this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Name);
				}
			}
		}

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
		[ExcludeFromCodeCoverage]
		public bool IsSelected
		{
			get
			{
				return isSelected;
			}
			set
			{
				if (!EqualityComparer<bool>.Default.Equals(isSelected, value))
				{
					this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
					isSelected = value;
					this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
				}
			}
		}

		public NameValue(string key, int value)
		{
			strBox = LangBindExtensions.BindTo<NameValue>(LanguageManager.Instance, key, this, (Expression<Func<NameValue, object>>)((NameValue x) => x.Name), (object[])null, (string)null, (string)null, false);
			Value = value;
		}

		public void Dispose()
		{
			((IDisposable)strBox).Dispose();
		}
	}

	internal class MonthDay : ObservableObject
	{
		private static readonly ILangStrBox haoBox;

		[ObservableProperty]
		private string? text;

		[ObservableProperty]
		private bool isSelected;

		public int Value { get; }

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
		[ExcludeFromCodeCoverage]
		public string? Text
		{
			get
			{
				return text;
			}
			set
			{
				if (!EqualityComparer<string>.Default.Equals(text, value))
				{
					this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Text);
					text = value;
					this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Text);
				}
			}
		}

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
		[ExcludeFromCodeCoverage]
		public bool IsSelected
		{
			get
			{
				return isSelected;
			}
			set
			{
				if (!EqualityComparer<bool>.Default.Equals(isSelected, value))
				{
					this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
					isSelected = value;
					this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
				}
			}
		}

		static MonthDay()
		{
			haoBox = LangBindExtensions.CreateLangBox(LanguageManager.Instance, "BackupPlanManager:Hao", (object[])null, (string)null, (string)null, false);
		}

		public MonthDay(int value)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			Value = value;
			if (value == -1)
			{
				Text = LanguageManager.Instance.Root["BackupPlanManager:LastDay", Array.Empty<object>()];
				return;
			}
			OnHaoBoxValueChanged(this, new LangValueChangeEventArgs((string)null, haoBox.Value));
			haoBox.ValueChanged += OnHaoBoxValueChanged;
		}

		private void OnHaoBoxValueChanged(object? sender, LangValueChangeEventArgs e)
		{
			Text = Value + e.New;
		}
	}

	[ObservableProperty]
	private Visibility weekVisibility;

	[ObservableProperty]
	private Visibility monthVisibility;

	[ObservableProperty]
	private Visibility intervalVisibility;

	[ObservableProperty]
	private bool isPreDay;

	[ObservableProperty]
	private bool isPreWeek;

	[ObservableProperty]
	private bool isPreMonth;

	[ObservableProperty]
	private int interval;

	[ObservableProperty]
	private TimeSpan startTime;

	[ObservableProperty]
	private bool lastDay;

	[ObservableProperty]
	private double windowHeight = 416.0;

	[ObservableProperty]
	private double windowWidth = 482.0;

	private readonly TimerBackup model;

	private readonly TimerBackup rawModel;

	private readonly ISnackbarService snackbarService;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private RelayCommand? okCommand;

	public ObservableCollection<NameValue> TotalWeekDay { get; } = new ObservableCollection<NameValue>();

	public ObservableCollection<MonthDay> TotalMonthDay { get; } = new ObservableCollection<MonthDay>();

	public ObservableCollection<string> RaiseTimes { get; } = new ObservableCollection<string>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility WeekVisibility
	{
		get
		{
			return weekVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(weekVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WeekVisibility);
				weekVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WeekVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility MonthVisibility
	{
		get
		{
			return monthVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(monthVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MonthVisibility);
				monthVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MonthVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility IntervalVisibility
	{
		get
		{
			return intervalVisibility;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(intervalVisibility, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IntervalVisibility);
				intervalVisibility = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IntervalVisibility);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreDay
	{
		get
		{
			return isPreDay;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isPreDay, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreDay);
				isPreDay = value;
				OnIsPreDayChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreDay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreWeek
	{
		get
		{
			return isPreWeek;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isPreWeek, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreWeek);
				isPreWeek = value;
				OnIsPreWeekChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreWeek);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPreMonth
	{
		get
		{
			return isPreMonth;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isPreMonth, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPreMonth);
				isPreMonth = value;
				OnIsPreMonthChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPreMonth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int Interval
	{
		get
		{
			return interval;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(interval, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Interval);
				interval = value;
				OnIntervalChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Interval);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public TimeSpan StartTime
	{
		get
		{
			return startTime;
		}
		set
		{
			if (!EqualityComparer<TimeSpan>.Default.Equals(startTime, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartTime);
				startTime = value;
				OnStartTimeChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartTime);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LastDay
	{
		get
		{
			return lastDay;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(lastDay, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LastDay);
				lastDay = value;
				OnLastDayChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LastDay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double WindowHeight
	{
		get
		{
			return windowHeight;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(windowHeight, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WindowHeight);
				windowHeight = value;
				OnWindowHeightChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WindowHeight);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double WindowWidth
	{
		get
		{
			return windowWidth;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(windowWidth, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WindowWidth);
				windowWidth = value;
				OnWindowWidthChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WindowWidth);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OkCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = okCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Ok);
				RelayCommand val2 = val;
				okCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public event Action<bool> RequestClose;

	public event Action<double> HeigthChanged;

	public event Action<double> WidthChanged;

	public TimerSettingViewModel(TimerBackup model)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected I4, but got Unknown
		rawModel = model;
		snackbarService = App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>();
		this.model = model.Clone();
		IsPreDay = (int)model.Type == 0;
		IsPreWeek = (int)model.Type == 1;
		IsPreMonth = (int)model.Type == 2;
		Interval = model.Interval;
		TimerBackupType type = model.Type;
		switch ((int)type)
		{
		case 0:
			WindowHeight = 416.0;
			WindowWidth = 482.0;
			break;
		case 1:
			WindowHeight = 470.0;
			WindowWidth = 521.0;
			break;
		case 2:
			WindowHeight = 600.0;
			WindowWidth = 684.0;
			break;
		}
		Init(model.SelectWeekDay, model.SelectMonthDay);
		if (Enumerable.Contains(model.SelectMonthDay, -1))
		{
			LastDay = true;
		}
	}

	private void Init(int[] selectWeekDays, int[] selectMonthDays)
	{
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Monday", 2)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 2)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Tuesday", 3)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 3)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Wednesday", 4)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 4)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Thursday", 5)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 5)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Friday", 6)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 6)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Saturday", 7)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 7)
		});
		TotalWeekDay.Add(new NameValue("BackupPlanManager:Sunday", 1)
		{
			IsSelected = Enumerable.Contains(selectWeekDays, 1)
		});
		for (int i = 1; i < 32; i++)
		{
			TotalMonthDay.Add(new MonthDay(i)
			{
				IsSelected = Enumerable.Contains(selectMonthDays, i)
			});
		}
		foreach (NameValue item in TotalWeekDay)
		{
			((ObservableObject)item).PropertyChanged += Item_PropertyChanged;
		}
		foreach (MonthDay item2 in TotalMonthDay)
		{
			((ObservableObject)item2).PropertyChanged += Item_PropertyChanged1;
		}
	}

	private void Item_PropertyChanged1(object? sender, PropertyChangedEventArgs e)
	{
		UpdateRaiseTimes();
	}

	private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		UpdateRaiseTimes();
	}

	[RelayCommand]
	public void Ok()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		UpdateRaiseTimes();
		if (((int)model.Type == 1 && model.SelectWeekDay.Length == 0) || ((int)model.Type == 2 && model.SelectMonthDay.Length == 0))
		{
			snackbarService.Show(string.Empty, LanguageManager.Instance.Root["BackupPlanManager:FailOkToast", Array.Empty<object>()]);
			return;
		}
		rawModel.Apply(model);
		RequestClose?.Invoke(obj: true);
	}

	private void UpdateRaiseTimes()
	{
		RaiseTimes.Clear();
		if (IsPreDay)
		{
			model.Type = (TimerBackupType)0;
		}
		else if (IsPreMonth)
		{
			model.Type = (TimerBackupType)2;
		}
		else if (IsPreWeek)
		{
			model.Type = (TimerBackupType)1;
		}
		model.SelectWeekDay = (from x in TotalWeekDay
			where x.IsSelected
			select x.Value into x
			orderby x
			select x).ToArray();
		model.SelectMonthDay = (from x in TotalMonthDay
			where x.IsSelected
			select x.Value into x
			orderby x
			select x).Concat((!LastDay) ? Array.Empty<int>() : new int[1] { -1 }).ToArray();
		model.Interval = Interval;
		model.StartTime = StartTime;
		if (IsPreDay)
		{
			model.Type = (TimerBackupType)0;
		}
		else if (IsPreWeek)
		{
			model.Type = (TimerBackupType)1;
		}
		else if (IsPreMonth)
		{
			model.Type = (TimerBackupType)2;
		}
		foreach (DateTime item in TimerBackupManager.GetTimeLocalAfter(model.ToCron(), 3))
		{
			RaiseTimes.Add(item.ToString("yyyy/MM/dd HH:mm:ss"));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsPreDayChanged(bool value)
	{
		if (value)
		{
			MonthVisibility = Visibility.Collapsed;
			WeekVisibility = Visibility.Collapsed;
			IntervalVisibility = Visibility.Visible;
			WindowHeight = 416.0;
			WindowWidth = 482.0;
		}
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsPreWeekChanged(bool value)
	{
		if (value)
		{
			MonthVisibility = Visibility.Collapsed;
			WeekVisibility = Visibility.Visible;
			IntervalVisibility = Visibility.Collapsed;
			WindowHeight = 470.0;
			WindowWidth = 521.0;
		}
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIsPreMonthChanged(bool value)
	{
		if (value)
		{
			MonthVisibility = Visibility.Visible;
			WeekVisibility = Visibility.Collapsed;
			IntervalVisibility = Visibility.Collapsed;
			WindowHeight = 556.0;
			WindowWidth = 684.0;
		}
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnIntervalChanged(int value)
	{
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnStartTimeChanged(TimeSpan value)
	{
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnLastDayChanged(bool value)
	{
		UpdateRaiseTimes();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnWindowHeightChanged(double value)
	{
		HeigthChanged?.Invoke(value);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnWindowWidthChanged(double value)
	{
		WidthChanged?.Invoke(value);
	}
}
