using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using SYC.Tool.Redis.Abstractions;
using SYC.Tool.Redis.Extendions.Builders;

namespace SYC.Tool.Redis.Extensions;

public static class AspExtensions
{
	public static IServiceCollection AddRedisClient(this IServiceCollection services, Action<RedisClientOptions> options)
	{
		RedisClientOptions redisClientOptions = new RedisClientOptions();
		options(redisClientOptions);
		RedisClientBuilder redisClientBuilder = new RedisClientBuilder().WithEndpoint(redisClientOptions.EndPoint).WithPassword(redisClientOptions.Password);
		if (redisClientOptions.ConnectTimeout.HasValue && redisClientOptions.ConnectTimeout > 0)
		{
			redisClientBuilder.WithConnectTimeout(redisClientOptions.ConnectTimeout.Value);
		}
		IRedisClient implementationInstance = redisClientBuilder.Build();
		services.AddSingleton(implementationInstance);
		return services;
	}

	public static IApplicationBuilder ConnectToRedis(this IApplicationBuilder app)
	{
		app.ApplicationServices.GetService<IRedisClient>()?.Init().Wait();
		return app;
	}
}
