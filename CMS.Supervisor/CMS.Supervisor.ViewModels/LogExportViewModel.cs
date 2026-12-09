using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Ao.Lang.Runtime;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace CMS.Supervisor.ViewModels;

public class LogExportViewModel : ObservableObject
{
	private readonly LogExportService _logExportService;

	[ObservableProperty]
	private DateTime _startDate = DateTime.Today;

	[ObservableProperty]
	private DateTime _endDate = DateTime.Today;

	[ObservableProperty]
	private bool _softwareLog = true;

	[ObservableProperty]
	private bool _communicationLog;

	[ObservableProperty]
	private bool _osLog;

	[ObservableProperty]
	private bool _databaseLog;

	[ObservableProperty]
	private string _softwareLogSize;

	[ObservableProperty]
	private string _communicationLogSize;

	[ObservableProperty]
	private string _osLogSize;

	[ObservableProperty]
	private string _databaseLogSize;

	public bool Confirmed { get; set; }

	public bool IsDateRangeValid
	{
		get
		{
			if (StartDate <= EndDate)
			{
				return (EndDate.Date - StartDate.Date).Days <= 6;
			}
			return false;
		}
	}

	public bool IsDateRangeInvalid => !IsDateRangeValid;

	public bool CanConfirm
	{
		get
		{
			if (IsDateRangeValid)
			{
				if (!SoftwareLog && !CommunicationLog && !OsLog)
				{
					return DatabaseLog;
				}
				return true;
			}
			return false;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime StartDate
	{
		get
		{
			return _startDate;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(_startDate, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StartDate);
				_startDate = value;
				OnStartDateChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StartDate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public DateTime EndDate
	{
		get
		{
			return _endDate;
		}
		set
		{
			if (!EqualityComparer<DateTime>.Default.Equals(_endDate, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.EndDate);
				_endDate = value;
				OnEndDateChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.EndDate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SoftwareLog
	{
		get
		{
			return _softwareLog;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_softwareLog, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SoftwareLog);
				_softwareLog = value;
				OnSoftwareLogChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SoftwareLog);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CommunicationLog
	{
		get
		{
			return _communicationLog;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_communicationLog, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CommunicationLog);
				_communicationLog = value;
				OnCommunicationLogChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CommunicationLog);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool OsLog
	{
		get
		{
			return _osLog;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_osLog, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OsLog);
				_osLog = value;
				OnOsLogChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OsLog);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DatabaseLog
	{
		get
		{
			return _databaseLog;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_databaseLog, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DatabaseLog);
				_databaseLog = value;
				OnDatabaseLogChanged(value);
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DatabaseLog);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string SoftwareLogSize
	{
		get
		{
			return _softwareLogSize;
		}
		[MemberNotNull("_softwareLogSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_softwareLogSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SoftwareLogSize);
				_softwareLogSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SoftwareLogSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string CommunicationLogSize
	{
		get
		{
			return _communicationLogSize;
		}
		[MemberNotNull("_communicationLogSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_communicationLogSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CommunicationLogSize);
				_communicationLogSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CommunicationLogSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string OsLogSize
	{
		get
		{
			return _osLogSize;
		}
		[MemberNotNull("_osLogSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_osLogSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OsLogSize);
				_osLogSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OsLogSize);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public string DatabaseLogSize
	{
		get
		{
			return _databaseLogSize;
		}
		[MemberNotNull("_databaseLogSize")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_databaseLogSize, value))
			{
				this.OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DatabaseLogSize);
				_databaseLogSize = value;
				this.OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DatabaseLogSize);
			}
		}
	}

	public LogExportViewModel(LogExportService logExportService)
	{
		_logExportService = logExportService;
		_databaseLogSize = (_osLogSize = (_communicationLogSize = (_softwareLogSize = LanguageManager.Instance.Root["Server:LogExport:SizeCalculating", Array.Empty<object>()])));
	}

	private void ResetSizesAndLoad()
	{
		string databaseLogSize = (OsLogSize = (CommunicationLogSize = (SoftwareLogSize = LanguageManager.Instance.Root["Server:LogExport:SizeCalculating", Array.Empty<object>()])));
		DatabaseLogSize = databaseLogSize;
		LoadSizesAsync();
	}

	public async Task LoadSizesAsync()
	{
		DateTime start = StartDate;
		DateTime end = EndDate;
		string unavailable = LanguageManager.Instance.Root["Server:LogExport:SizeUnavailable", Array.Empty<object>()];
		IReadOnlyList<string> logPaths = LogExportService.GetSoftwareLogRootPaths();
		string commLogPath = LogExportService.GetCommunicationLogPath();
		Task task = Task.Run(async () =>
		{
			_ = 1;
			try
			{
				long fileSize = LogExportService.GetSoftwareLogSize(logPaths, start, end);
				long eventCount = 0L;
				long dataCount = 0L;
				try
				{
					eventCount = await _logExportService.GetEventDebugCountAsync(start, end);
				}
				catch
				{
				}
				try
				{
					dataCount = await _logExportService.GetDataDebugCountAsync(start, end);
				}
				catch
				{
				}
				SoftwareLogSize = FileUtilHelper.FormatBytes(fileSize + (eventCount + dataCount) * 1024);
			}
			catch
			{
				SoftwareLogSize = unavailable;
			}
		});
		Task task2 = Task.Run(() =>
		{
			try
			{
				long communicationLogSize = LogExportService.GetCommunicationLogSize(commLogPath, start, end);
				CommunicationLogSize = FileUtilHelper.FormatBytes(communicationLogSize);
			}
			catch
			{
				CommunicationLogSize = unavailable;
			}
		});
		Task task3 = Task.Run(() =>
		{
			try
			{
				long num = LogExportService.CountOsLogEvents(start, end);
				OsLogSize = string.Format(LanguageManager.Instance.Root["Server:LogExport:OsLogEventCount", Array.Empty<object>()] ?? "{0}", num);
			}
			catch
			{
				OsLogSize = unavailable;
			}
		});
		Task task4 = Task.Run(async () =>
		{
			try
			{
				long num = await _logExportService.GetDatabaseLogSizeAsync(start, end);
				DatabaseLogSize = ((num >= 0) ? FileUtilHelper.FormatBytes(num) : unavailable);
			}
			catch
			{
				DatabaseLogSize = unavailable;
			}
		});
		await Task.WhenAll(task, task2, task3, task4);
	}

	public LogExportOptions ToOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		return new LogExportOptions
		{
			SoftwareLog = SoftwareLog,
			CommunicationLog = CommunicationLog,
			OsLog = OsLog,
			DatabaseLog = DatabaseLog
		};
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnStartDateChanged(DateTime value)
	{
		this.OnPropertyChanged("IsDateRangeValid");
		this.OnPropertyChanged("IsDateRangeInvalid");
		this.OnPropertyChanged("CanConfirm");
		if (IsDateRangeValid)
		{
			ResetSizesAndLoad();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnEndDateChanged(DateTime value)
	{
		this.OnPropertyChanged("IsDateRangeValid");
		this.OnPropertyChanged("IsDateRangeInvalid");
		this.OnPropertyChanged("CanConfirm");
		if (IsDateRangeValid)
		{
			ResetSizesAndLoad();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnSoftwareLogChanged(bool value)
	{
		this.OnPropertyChanged("CanConfirm");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnCommunicationLogChanged(bool value)
	{
		this.OnPropertyChanged("CanConfirm");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnOsLogChanged(bool value)
	{
		this.OnPropertyChanged("CanConfirm");
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	private void OnDatabaseLogChanged(bool value)
	{
		this.OnPropertyChanged("CanConfirm");
	}
}
