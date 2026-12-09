using System;
using System.Linq.Expressions;
using AutoMapper;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.Debugs.Abstractions.Repositories;
using CMS.Unit.Debugs.Abstractions.Services;
using CMS.Unit.Debugs.Models.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.Debugs.Services;

/// <summary>
///
/// </summary>
public class EventQueueService : DebugQueueBaseService<EventDebugCreateDto, EventDebug, IEventDebugRepository>, IEventDebugQueueService
{
	protected override string KeepDayConfigName => "DataDebug:EventDebugKeepDays";

	protected override Expression<Func<EventDebug, bool>> DeletePredicate => (EventDebug e) => e.RecordTime < DateTime.Now.AddDays(-_keepDays);

	protected override Expression<Func<EventDebug, DateTime>> OrderBySelector => (EventDebug e) => e.RecordTime;

	public EventQueueService(IMapper mapper, ILogger<EventQueueService> logger, IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
		: base(mapper, (ILogger)logger, configuration, serviceScopeFactory)
	{
	}
}
