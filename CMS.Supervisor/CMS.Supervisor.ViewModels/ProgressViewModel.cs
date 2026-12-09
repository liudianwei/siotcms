using System;
using System.Windows;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CMS.Supervisor.ViewModels;

public class ProgressViewModel : ObservableObject
{
	private bool _isInitialized;

	private double processPercentage;

	private string _message = string.Empty;

	public Window? View { get; set; }

	public string Title { get; set; }

	public double ProcessPercentage
	{
		get
		{
			return processPercentage;
		}
		set
		{
			processPercentage = value;
			this.OnPropertyChanged("ProcessPercentage");
			ProcessSuccess();
		}
	}

	public string Message
	{
		get
		{
			return _message;
		}
		set
		{
			_message = value;
			this.OnPropertyChanged("Message");
		}
	}

	public ProgressViewModel()
	{
		Title = LanguageManager.Instance.Root["Plugin:PluginInstall", Array.Empty<object>()];
	}

	public ProgressViewModel(string title)
	{
		Title = title;
	}

	private void ProcessSuccess()
	{
		if (ProcessPercentage >= 100.0)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				View?.Close();
			}));
		}
	}
}
