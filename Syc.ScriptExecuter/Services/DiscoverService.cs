using System.Net.Http.Json;
using Grpc.Net.Client;
using Microsoft.Extensions.Logging;
using Syc.ScriptExecuter.Service;

namespace Syc.ScriptExecuter.Services;

public class DiscoverService
{
    private readonly HttpClient client;
    private Guid? id;
    private Task? pingTask;
    private GrpcChannel? channel;
    private Executing.ExecutingClient? executing;

    public Task? PingTask => pingTask;
    public Executing.ExecutingClient? Executing => executing;
    public ServerAddressModel Server { get; }
    public bool IsConnected => id.HasValue;
    public Uri DiscoverUri { get; }
    public Uri PingUri { get; }
    public Uri GrpcUri { get; }
    public ILogger<DiscoverService> Logger { get; }
    public TimeSpan CheckDelayTime { get; }

    public DiscoverService(
        Uri discoverUri,
        Uri pingUri,
        Uri grpcUri,
        ILogger<DiscoverService> logger,
        TimeSpan checkDelayTime,
        ServerAddressModel server)
    {
        DiscoverUri = discoverUri;
        PingUri = pingUri;
        GrpcUri = grpcUri;
        Logger = logger;
        CheckDelayTime = checkDelayTime;
        Server = server;

        client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public void Start()
    {
        if (Server.Addresses.Count == 0)
        {
            Logger.LogWarning("The listen address is empty.");
        }

        pingTask = Task.Factory.StartNew(LoopCheckAsync, TaskCreationOptions.LongRunning).Unwrap();
    }

    private async Task LoopCheckAsync()
    {
        while (true)
        {
            try
            {
                if (!id.HasValue)
                {
                    id = await CoverAsync();
                    if (id.HasValue)
                    {
                        channel ??= GrpcChannel.ForAddress(GrpcUri);
                        executing ??= new Executing.ExecutingClient(channel);
                        Logger.LogInformation("Succeed to cover result {id}", id);
                    }
                }
                else
                {
                    var uri = $"{PingUri}?id={id}";
                    var res = await client.GetStringAsync(uri);
                    if (!bool.TryParse(res, out var ok) || !ok)
                    {
                        Logger.LogWarning("While call {uri} result is {res} disconnected, now try cover", uri, res);
                        id = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Loop check fail {id}", id);
                id = null;
            }

            await Task.Delay(CheckDelayTime);
        }
    }

    private async Task<Guid?> CoverAsync()
    {
        var first = Server.Addresses.FirstOrDefault();
        if (string.IsNullOrEmpty(first))
        {
            return null;
        }

        Logger.LogInformation("Now try cover with {first}", first);
        using var response = await client.PostAsJsonAsync(DiscoverUri, new { uri = first });
        response.EnsureSuccessStatusCode();
        var raw = (await response.Content.ReadAsStringAsync()).Trim('"');
        return Guid.TryParse(raw, out var parsed) ? parsed : null;
    }
}
