using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace SYC.Threading;

public static class ApplicationLogging
{
    private static ILoggerFactory? _factory;
    private static readonly Lazy<ILoggerFactory> _factoryLazy = new(() => NullLoggerFactory.Instance);

    public static ILoggerFactory LoggerFactory => _factory ?? _factoryLazy.Value;

    public static IHost UseStaticShareLoggerFactory(this IHost host, ILoggerFactory? factory = null)
    {
        _factory = factory ?? host.Services.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        return host;
    }

    public static IApplicationBuilder UseStaticShareLoggerFactory(this IApplicationBuilder app, ILoggerFactory? factory = null)
    {
        _factory = factory ?? app.ApplicationServices.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        return app;
    }

    public static ILogger<T> CreateLogger<T>() => LoggerFactory.CreateLogger<T>();
    public static ILogger CreateLogger(string categoryName) => LoggerFactory.CreateLogger(categoryName);
}
