using System;
using System.Linq;
using System.Reflection;
using Ao.Cache;
using Ao.Cache.Core.Annotations;
using Microsoft.Extensions.DependencyInjection;

internal static class EnableProxyServiceExtensions
{
	public static IServiceCollection AddProxy<T>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Scoped)
	{
		return services.AddProxy(typeof(T), lifetime);
	}

	public static IServiceCollection AddProxy(this IServiceCollection services, Type targetType, ServiceLifetime lifetime = ServiceLifetime.Scoped)
	{
		bool isClass = targetType.IsClass;
		Type x = targetType.Assembly.GetExportedTypes().Where((Type element) =>
		{
			CacheProxyByAttribute customAttribute = element.GetCustomAttribute<CacheProxyByAttribute>();
			return customAttribute != null && customAttribute.ProxyType == targetType;
		}).FirstOrDefault();
		if (x == null)
		{
			throw new ArgumentException($"Type {targetType} has not any CacheProxyByAttribute, ensure it is auto-gen, and version is right");
		}
		if (x != null)
		{
			if (isClass)
			{
				services.Add(new ServiceDescriptor(targetType, x, lifetime));
			}
			else
			{
				CacheProxyAttribute attr = targetType.GetCustomAttribute<CacheProxyAttribute>();
				if (attr == null)
				{
					throw new ArgumentException($"Type {targetType} does not has attribute {typeof(CacheProxyAttribute)}");
				}
				x.GetCustomAttribute<CacheProxyByAttribute>();
				services.Add(new ServiceDescriptor(attr.ProxyType, attr.ProxyType, lifetime));
				services.Add(new ServiceDescriptor(targetType, (IServiceProvider provider) => ActivatorUtilities.CreateInstance(provider, x, ActivatorUtilities.CreateInstance(provider, attr.ProxyType), provider.GetRequiredService<IDataFinderFactory>()), lifetime));
			}
		}
		return services;
	}
}
