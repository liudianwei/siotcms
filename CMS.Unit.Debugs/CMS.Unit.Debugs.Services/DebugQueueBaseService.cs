using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AutoMapper;
using CMS.Framework.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Unit.Debugs.Services;

/// <summary>
///
/// </summary>
public abstract class DebugQueueBaseService<TCreateDto, TEntity, TRepository> where TEntity : class where TRepository : IRepository<TEntity>
{
	private readonly ILogger _logger;

	private readonly IConfiguration _configuration;

	private DateTime _lastExecution = DateTime.Now;

	private int _delay = 1000;

	private int _maxCount = 10000;

	private int _deleteExpiredDelay = 30000;

	private int _roundMaxCount = 100;

	private ConcurrentBag<TCreateDto> List = new ConcurrentBag<TCreateDto>();

	private readonly IMapper _mapper;

	private readonly IServiceScopeFactory _serviceScopeFactory;

	protected int _keepDays = 3;

	protected abstract string KeepDayConfigName { get; }

	protected abstract Expression<Func<TEntity, bool>> DeletePredicate { get; }

	protected abstract Expression<Func<TEntity, DateTime>> OrderBySelector { get; }

	public DebugQueueBaseService(IMapper mapper, ILogger logger, IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
	{
		_logger = logger;
		_configuration = configuration;
		_mapper = mapper;
		_serviceScopeFactory = serviceScopeFactory;
		if (!int.TryParse(_configuration[KeepDayConfigName], out _keepDays))
		{
			_keepDays = 3;
		}
		_logger.LogInformation($"数据保留天数：{_keepDays}");
		_logger.LogInformation($"数据入库线程开始处理，处理间隔：{_delay}ms");
		new BackgroundThreadHelper(TimeSpan.FromMilliseconds(_delay), () =>
		{
			FlushThreadFuncAsync().GetAwaiter().GetResult();
		}).Start();
	}

	/// <inheritdoc />
	public async Task AddAsync(List<TCreateDto> dtos, bool async = true)
	{
		if (dtos == null || dtos.Count <= 0)
		{
			return;
		}
		if (async)
		{
			foreach (TCreateDto dto in dtos)
			{
				List.Add(dto);
			}
			return;
		}
		Stopwatch st = Stopwatch.StartNew();
		using (IServiceScope scope = _serviceScopeFactory.CreateScope())
		{
			TRepository requiredService = scope.ServiceProvider.GetRequiredService<TRepository>();
			IEnumerable<TEntity> entities = _mapper.Map<IEnumerable<TEntity>>(dtos);
			await requiredService.AddRangeAsync(entities);
		}
		st.Stop();
		if (_logger.IsEnabled(LogLevel.Trace))
		{
			_logger.LogInformation($"入库数据量：{dtos.Count} 耗时：{st.ElapsedMilliseconds}");
		}
	}

	private async Task FlushThreadFuncAsync()
	{
		if (List.Count > 0)
		{
			List<TCreateDto> readyItems = GetReadyItems();
			if (readyItems.Count > 0)
			{
				try
				{
					await AddAsync(readyItems, async: false);
				}
				catch (Exception exception)
				{
					_logger.LogError(exception, "数据入库出现异常");
				}
			}
		}
		if (_lastExecution.AddMilliseconds(_deleteExpiredDelay) < DateTime.Now)
		{
			try
			{
				await DeleteExpiredDataAsync();
			}
			catch (Exception exception2)
			{
				_logger.LogError(exception2, "删除出现异常");
			}
			TryDiscard();
			_lastExecution = DateTime.Now;
		}
	}

	private void TryDiscard()
	{
		if (List.Count > _maxCount)
		{
			_logger.LogWarning($"数据超过积压上限：{List.Count}>{_maxCount}，进行数据丢弃");
			for (int i = 0; i < List.Count - _maxCount; i++)
			{
				List.TryTake(out var _);
			}
			_logger.LogWarning($"丢弃完成后数据量：{List.Count}");
		}
	}

	private List<TCreateDto> GetReadyItems()
	{
		List<TCreateDto> list = new List<TCreateDto>();
		for (int i = 0; i < _roundMaxCount; i++)
		{
			if (!List.TryTake(out var result))
			{
				break;
			}
			list.Add(result);
		}
		return list;
	}

	private async Task DeleteExpiredDataAsync()
	{
		Stopwatch st = Stopwatch.StartNew();
		int count = _deleteExpiredDelay / _delay * _roundMaxCount;
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		TRepository repository = scope.ServiceProvider.GetRequiredService<TRepository>();
		List<TEntity> deleteItems = await repository.AsQueryable().Where(DeletePredicate).OrderBy(OrderBySelector)
			.Take(count)
			.ToListAsync();
		if (deleteItems.Count > 0)
		{
			await repository.DeleteRangeAsync(deleteItems);
			st.Stop();
			_logger.LogInformation($"删除数据，预期数量：{count}，实际数量：{deleteItems.Count} 耗时：{st.ElapsedMilliseconds}");
		}
	}
}
