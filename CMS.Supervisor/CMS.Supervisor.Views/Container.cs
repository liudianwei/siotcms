using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using Ao.Lang.Runtime;
using CMS.Supervisor.ViewModels;
using CMS.Supervisor.Views.Controls;
using CMS.Supervisor.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui.Common;
using Wpf.Ui.Controls;
using Wpf.Ui.Controls.Interfaces;
using Wpf.Ui.Controls.Navigation;
using Wpf.Ui.Mvvm.Contracts;
using Wpf.Ui.TaskBar;

namespace CMS.Supervisor.Views;

public partial class Container : UiWindow, INavigationWindow
{
	private bool _initialized;

	private readonly ITaskBarService _taskBarService;

	private NotifyIcon _notifyIcon;


	public ContainerViewModel ViewModel { get; }

	public Container(ContainerViewModel viewModel, IPageService pageService, INavigationService navigationService, ISnackbarService snackbarService, IDialogService dialogService, ITaskBarService taskBarService)
	{
		ViewModel = viewModel;
		((FrameworkElement)this).DataContext = this;
		_taskBarService = taskBarService;
		InitializeComponent();
		SetPageService(pageService);
		navigationService.SetNavigationControl((INavigation)(object)RootNavigation);
		snackbarService.SetSnackbarControl((ISnackbarControl)(object)RootSnackbar);
		dialogService.SetDialogControl((IDialogControl)(object)RootDialog);
		((FrameworkElement)this).Loaded += (object _, RoutedEventArgs _) =>
		{
			InvokeSplashScreen();
		};
	}

	public Frame GetFrame()
	{
		return RootFrame;
	}

	public INavigation GetNavigation()
	{
		return (INavigation)(object)RootNavigation;
	}

	public bool Navigate(Type pageType)
	{
		return ((NavigationBase)RootNavigation).Navigate(pageType);
	}

	public void SetPageService(IPageService pageService)
	{
		((NavigationBase)RootNavigation).PageService = pageService;
	}

	public void ShowWindow()
	{
		((Window)this).Show();
	}

	public void CloseWindow()
	{
		((Window)this).Close();
	}

	private void InvokeSplashScreen()
	{
		if (_initialized)
		{
			return;
		}
		_initialized = true;
		if (ViewModel.StartInTary())
		{
			((UIElement)this).Visibility = Visibility.Hidden;
		}
		RootMainGrid.Visibility = Visibility.Collapsed;
		if (ViewModel.FirstOpen)
		{
			ViewModel.Refresh(isInstalling: true);
			if (_notifyIcon != null)
			{
				_notifyIcon.Menu.ItemsSource = ViewModel.TrayMenuItems;
			}
			guideControl.Visibility = Visibility.Visible;
			guideControl.ViewModel.Exiting += () =>
			{
				ViewModel.Refresh(isInstalling: false);
				if (_notifyIcon != null)
				{
					_notifyIcon.Menu.ItemsSource = ViewModel.TrayMenuItems;
				}
				guideControl.Visibility = Visibility.Collapsed;
				if (!guideControl.ViewModel.ShouldStart)
				{
					RootMainGrid.Visibility = Visibility.Visible;
					Navigate(typeof(ServerPage));
					App.AppServiceScope.ServiceProvider.GetRequiredService<ISnackbarService>().Show(LanguageManager.Instance.Root["Server:Settings", Array.Empty<object>()], LanguageManager.Instance.Root["Server:Message:UsedProjectNotExist", Array.Empty<object>()]);
				}
				else
				{
					Start();
				}
			};
		}
		else
		{
			Start();
		}
	}

	private void Start()
	{
		RootWelcomeGrid.Visibility = Visibility.Visible;
		_taskBarService.SetState((Window)(object)this, (TaskBarProgressState)1);
		Task.Run(async () =>
		{
			await ((DispatcherObject)this).Dispatcher.InvokeAsync((Action)(() =>
			{
				ViewModel.InitTrial();
			}));
			await ViewModel.InitRemoteAsync();
			bool result = await ViewModel.InitAsync();
			ViewModel.RigisterProcessServiceStop();
			await ((DispatcherObject)this).Dispatcher.InvokeAsync<Task>((Func<Task>)(async () =>
			{
				RootWelcomeGrid.Visibility = Visibility.Hidden;
				RootMainGrid.Visibility = Visibility.Visible;
				Navigate(typeof(DashboardPage));
				_taskBarService.SetState((Window)(object)this, (TaskBarProgressState)0);
				await ViewModel.InitAnalyzeAsync();
				if (result)
				{
					((UIElement)this).Visibility = Visibility.Hidden;
					App.ToastNotification(LanguageManager.Instance.Root["App:Title", Array.Empty<object>()], LanguageManager.Instance.Root["App:Running", Array.Empty<object>()]);
				}
				else
				{
					Navigate(typeof(ServerPage));
				}
			}));
			return true;
		});
		ViewModel.Exiting += ViewModel_Exiting;
	}

	private void ViewModel_Exiting1()
	{
		throw new NotImplementedException();
	}

	private async void ViewModel_Exiting()
	{
		await ((DispatcherObject)this).Dispatcher.InvokeAsync((Action)(() =>
		{
			ShowWindow();
			RootMainGrid.Visibility = Visibility.Collapsed;
			RootWelcomeGrid.Visibility = Visibility.Visible;
		}));
	}

	private void NotifyIcon_Loaded(object sender, RoutedEventArgs e)
	{
		_notifyIcon = (NotifyIcon)((sender is NotifyIcon) ? sender : null);
		_notifyIcon.Menu = new ContextMenu();
		_notifyIcon.Menu.ItemsSource = ViewModel.TrayMenuItems;
	}

	private void NotifyIcon_LeftClick(NotifyIcon sender, RoutedEventArgs e)
	{
		ShowWindow();
	}

	private void RootNavigation_Navigated(INavigation sender, RoutedNavigationEventArgs e)
	{
	}

	private void UiWindow_Closing(object sender, CancelEventArgs e)
	{
		((UIElement)this).Visibility = Visibility.Hidden;
		e.Cancel = true;
	}



}
