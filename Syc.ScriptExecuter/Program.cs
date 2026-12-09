using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Logging;
using NLog.Web;
using Syc.ScriptExecuter.Services;

namespace Syc.ScriptExecuter;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Host.UseNLog();
        builder.Services.AddLogging();

        var cacheSize = builder.Configuration.GetValue("Executing:CacheSize", LruCache<string, object>.DefaultCacheSize);
        var registUrl = builder.Configuration.GetValue<string>("CMS:Regist") ?? "http://127.0.0.1:18000/api/v1/scripts/discover/regist";
        var pingUrl = builder.Configuration.GetValue<string>("CMS:Ping") ?? "http://127.0.0.1:18000/api/v1/scripts/discover/ping";
        var grpcUrl = builder.Configuration.GetValue<string>("CMS:Grpc") ?? "http://127.0.0.1:18001";
        var checkDelay = builder.Configuration.GetValue("CMS:CheckDelayTime", TimeSpan.FromSeconds(5));

        builder.Services.AddSingleton<ScriptInfoManager>();
        builder.Services.AddSingleton(sp =>
            new ScriptEngine(cacheSize, sp.GetRequiredService<ILogger<ScriptEngine>>(), sp.GetRequiredService<ScriptInfoManager>()));
        builder.Services.AddSingleton(sp =>
        {
            var server = sp.GetRequiredService<IServer>();
            var rawAddresses = server.Features.Get<IServerAddressesFeature>()?.Addresses.ToArray() ?? Array.Empty<string>();
            var resolved = rawAddresses
                .Select(a => a.Replace("[::]", "127.0.0.1").Replace("*", "127.0.0.1").Replace("+", "127.0.0.1"))
                .ToArray();
            var model = new ServerAddressModel
            {
                RawAddresses = rawAddresses,
                Addresses = resolved,
                Maked = resolved
            };
            return new DiscoverService(
                new Uri(registUrl),
                new Uri(pingUrl),
                new Uri(grpcUrl),
                sp.GetRequiredService<ILogger<DiscoverService>>(),
                checkDelay,
                model);
        });

        builder.Services.AddGrpc();
        builder.Services.AddGrpcReflection();
        builder.Services.AddControllers().AddNewtonsoftJson();

        var app = builder.Build();
        app.MapGrpcService<ScriptInfoService>();
        app.MapGrpcService<ScriptingService>();
        app.MapGrpcReflectionService();
        app.MapControllers();

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            app.Services.GetRequiredService<DiscoverService>().Start();
        });

        app.Run();
    }
}
