using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui.Mvvm.Contracts;

namespace CMS.Supervisor.Services;

public class PageService : IPageService, IDisposable
{
	private readonly IServiceScope _servicePageScope;

	public PageService(IServiceScopeFactory serviceScopeFactory)
	{
		_servicePageScope = serviceScopeFactory.CreateScope();
	}

	public void Dispose()
	{
		_servicePageScope.Dispose();
	}

	public T? GetPage<T>() where T : class
	{
		if (!typeof(FrameworkElement).IsAssignableFrom(typeof(T)))
		{
			throw new InvalidOperationException("The page should be a WPF control.");
		}
		return (T)_servicePageScope.ServiceProvider.GetService(typeof(T));
	}

	public FrameworkElement? GetPage(Type pageType)
	{
		if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
		{
			throw new InvalidOperationException("The page should be a WPF control.");
		}
		return _servicePageScope.ServiceProvider.GetService(pageType) as FrameworkElement;
	}
}
