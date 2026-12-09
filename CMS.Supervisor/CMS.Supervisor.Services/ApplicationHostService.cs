using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CMS.Supervisor.Models;
using CMS.Supervisor.ViewModels.OnlineUpdate;
using CMS.Supervisor.Views;
using CMS.Supervisor.Views.OnlineUpdate;
using CMS.Supervisor.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.Services;

public class ApplicationHostService : IHostedService
{
	private INavigationWindow? _navigationWindow;

	private readonly IServiceProvider _serviceProvider;

	private UpdateWindow _updateWindow;

	public ApplicationHostService(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await HandleActivationAsync();
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await Task.CompletedTask;
	}

	private async Task HandleActivationAsync()
	{
		await Task.CompletedTask;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		int num = Array.IndexOf(Environment.GetCommandLineArgs(), "--appFunctionMode");
		if (((num > 0) ? Environment.GetCommandLineArgs()[num + 1] : string.Empty) == ((object)(AppFunctionMode)2/*cast due to constrained. prefix*/).ToString())
		{
			if (Enumerable.Contains(commandLineArgs, "--now"))
			{
				UpdateWindowViewModel vm = _serviceProvider.GetRequiredService<UpdateWindowViewModel>();
				await vm.InitInfo();
				vm.OnUpdateIncrement();
			}
			else if (!Application.Current.Windows.OfType<UpdateWindow>().Any())
			{
				_updateWindow = _serviceProvider.GetRequiredService<UpdateWindow>();
				_updateWindow.Show();
			}
		}
		else if (!Application.Current.Windows.OfType<Container>().Any())
		{
			_navigationWindow = App.AppServiceScope.ServiceProvider.GetRequiredService<INavigationWindow>();
			_navigationWindow.ShowWindow();
			_navigationWindow.Navigate(typeof(DashboardPage));
		}
		await Task.CompletedTask;
	}
}
