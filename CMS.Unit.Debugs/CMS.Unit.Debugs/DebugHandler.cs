using System;
using System.Threading;
using System.Threading.Tasks;
using CMS.Unit.Debugs.Abstractions;
using CMS.Unit.Debugs.Abstractions.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Debugs;

/// <summary>
/// 数据调试-事件处理.
/// </summary>
public class DebugHandler : IRequestHandler<DataDebugAddListRequest>, IRequestHandler<DataDebugAddListRequest, MediatR.Unit>, IRequestHandler<EventDebugAddListRequest>, IRequestHandler<EventDebugAddListRequest, MediatR.Unit>
{
	private readonly IServiceScopeFactory _scopeFactory;

	private readonly ILogger _logger;

	public DebugHandler(ILogger<DebugHandler> logger, IServiceScopeFactory scopeFactory)
	{
		_logger = logger;
		_scopeFactory = scopeFactory;
	}

	/// <inheritdoc />
	public async Task<MediatR.Unit> Handle(DataDebugAddListRequest request, CancellationToken cancellationToken)
	{
		if (request != null && request.DTOs?.Count > 0)
		{
			try
			{
				using IServiceScope scope = _scopeFactory.CreateScope();
				await scope.ServiceProvider.GetRequiredService<IDataDebugQueueService>().AddAsync(request.DTOs);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "插入数据调试数据");
			}
		}
		return MediatR.Unit.Value;
	}

	/// <inheritdoc />
	public async Task<MediatR.Unit> Handle(EventDebugAddListRequest request, CancellationToken cancellationToken)
	{
		if (request != null && request.DTOs?.Count > 0)
		{
			try
			{
				using IServiceScope scope = _scopeFactory.CreateScope();
				await scope.ServiceProvider.GetRequiredService<IEventDebugQueueService>().AddAsync(request.DTOs);
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "插入事件调试数据");
			}
		}
		return MediatR.Unit.Value;
	}
}
