using System;
using System.Linq.Expressions;
using AutoMapper;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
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
public class DebugQueueService : DebugQueueBaseService<DataDebugCreateDto, DataDebug, IDataDebugRepository>, IDataDebugQueueService
{
	protected override string KeepDayConfigName => "DataDebug:DataDebugKeepDays";

	protected override Expression<Func<DataDebug, bool>> DeletePredicate => (DataDebug e) => e.RecordTime < DateTime.Now.AddDays(-_keepDays);

	protected override Expression<Func<DataDebug, DateTime>> OrderBySelector => (DataDebug e) => e.RecordTime;

	public DebugQueueService(IMapper mapper, ILogger<DebugQueueService> logger, IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
		: base(mapper, (ILogger)logger, configuration, serviceScopeFactory)
	{
	}
}
