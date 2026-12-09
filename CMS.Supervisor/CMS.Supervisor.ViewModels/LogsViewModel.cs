using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Ui.Common.Interfaces;

namespace CMS.Supervisor.ViewModels;

public class LogsViewModel : ObservableObject, INavigationAware
{
	private bool _isInitialized;

	public void OnNavigatedTo()
	{
		if (!_isInitialized)
		{
			InitializeViewModel();
		}
	}

	public void OnNavigatedFrom()
	{
	}

	private void InitializeViewModel()
	{
		_isInitialized = true;
	}
}
