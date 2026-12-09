using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue;
using Grpc.Core;
using Grpc.Net.Client;
using Grpc.Net.Client.Configuration;
using Microsoft.Extensions.Logging;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.RuntimeVariable;

internal class SiotInterfaceServicePool : IDisposable, ISiotRemote
{
	private SiotInterfaceService[] services;

	public string Address { get; }

	public ILoggerFactory LoggerFactory { get; }

	public int MaximumRetained { get; set; } = 100;

	public IServiceProvider ServiceProvider { get; }

	public TimeSpan Timeout { get; } = TimeSpan.FromSeconds(5.0);

	public SiotInterfaceServicePool(string address, ILoggerFactory loggerFactory, TimeSpan timeout, IServiceProvider serviceProvider)
	{
		LoggerFactory = loggerFactory;
		Address = address;
		Timeout = timeout;
		ServiceProvider = serviceProvider;
	}

	public async Task RebuildAsync()
	{
		Dispose();
		services = new SiotInterfaceService[MaximumRetained];
		for (int i = 0; i < MaximumRetained; i++)
		{
			GrpcChannel channel = GrpcChannel.ForAddress(Address, new GrpcChannelOptions
			{
				LoggerFactory = LoggerFactory,
				ServiceConfig = new ServiceConfig
				{
					MethodConfigs = 
					{
						new MethodConfig
						{
							Names = { MethodName.Default },
							RetryPolicy = new RetryPolicy
							{
								MaxAttempts = 5,
								InitialBackoff = TimeSpan.FromSeconds(1.0),
								MaxBackoff = TimeSpan.FromSeconds(5.0),
								BackoffMultiplier = 1.5,
								RetryableStatusCodes = { StatusCode.Unavailable }
							}
						}
					}
				},
				HttpHandler = new SocketsHttpHandler
				{
					PooledConnectionIdleTimeout = System.Threading.Timeout.InfiniteTimeSpan,
					EnableMultipleHttp2Connections = true
				},
				ServiceProvider = ServiceProvider
			});
			SiotInterfaceService ser = new SiotInterfaceService(channel, LoggerFactory.CreateLogger<SiotInterfaceService>())
			{
				Timeout = Timeout
			};
			await ser.InitAsync();
			services[i] = ser;
		}
	}

	public void Dispose()
	{
		if (services != null)
		{
			for (int i = 0; i < services.Length; i++)
			{
				services[i].Dispose();
			}
			services = Array.Empty<SiotInterfaceService>();
		}
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, SiotTagDataQuality>>> WriteTagsAsync(IReadOnlyDictionary<string, string> tagValues, Guid traceId)
	{
		return services[Random.Shared.Next(0, services.Length)].WriteTagsAsync(tagValues, traceId);
	}

	public Task<SiotReadWriteResult<IReadOnlyDictionary<string, CMS.Unit.RuntimeValue.SiotTagValue>>> ReadTagsAsync(IReadOnlyList<string> tags, SiotTagReadTagMode mode, Guid traceId)
	{
		return services[Random.Shared.Next(0, services.Length)].ReadTagsAsync(tags, mode, traceId);
	}
}
