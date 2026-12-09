using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.RuntimeDB;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SYC.Threading;

namespace CMS.Unit.ScheduledTask.Services;

public class ScheduledLogService : IScheduledLogService
{
	private readonly IServiceScopeFactory _scopeFactory;

	private readonly ILogger<ScheduledLogService> _logger;

	private readonly ConcurrentQueue<ScheduledLog> _createQueue = new ConcurrentQueue<ScheduledLog>();

	private readonly ConcurrentQueue<ScheduledLog> _updateQueue = new ConcurrentQueue<ScheduledLog>();

	public ScheduledLogService(ILogger<ScheduledLogService> logger, IServiceScopeFactory scopeFactory)
	{
		_logger = logger;
		_scopeFactory = scopeFactory;
		new BackgroundThreadHelper(TimeSpan.FromMilliseconds(1000.0), FlushThreadFunc).Start();
	}

	public Task CreateAsync(Guid id, Guid scheduledTaskId, DateTime startTime, bool frequent = false)
	{
		ScheduledLog item = new ScheduledLog
		{
			Id = id,
			ScheduledTaskId = scheduledTaskId,
			StartTime = startTime,
			Frequent = frequent
		};
		_createQueue.Enqueue(item);
		return Task.CompletedTask;
	}

	public Task UpdateAsync(Guid id, DateTime endTime, bool success)
	{
		ScheduledLog scheduledLog = new ScheduledLog
		{
			Id = id,
			EndTime = endTime,
			Success = success
		};
		if (!TryUpdateInCreateQueue(scheduledLog))
		{
			_updateQueue.Enqueue(scheduledLog);
		}
		return Task.CompletedTask;
	}

	public async Task<int> DeleteBeforeTimeAsync(DateTime time)
	{
		using IServiceScope scope = _scopeFactory.CreateScope();
		RuntimeDbContext dbContext = scope.ServiceProvider.GetRequiredService<RuntimeDbContext>();
		List<ScheduledLog> logs = await dbContext.ScheduledLogs.Where((ScheduledLog log) => log.StartTime < time).ToListAsync();
		if (logs.Count == 0)
		{
			return 0;
		}
		dbContext.ScheduledLogs.RemoveRange(logs);
		await ((DbContext)(object)dbContext).SaveChangesAsync(default(CancellationToken));
		return logs.Count;
	}

	private bool TryUpdateInCreateQueue(ScheduledLog entity)
	{
		bool result = false;
		Queue<ScheduledLog> queue = new Queue<ScheduledLog>();
		ScheduledLog result2;
		while (_createQueue.TryDequeue(out result2))
		{
			if (result2.Id == entity.Id)
			{
				result2.EndTime = entity.EndTime;
				result2.Duration = (long)(result2.EndTime.Value - result2.StartTime).TotalMilliseconds;
				result2.Success = entity.Success;
				result = true;
			}
			queue.Enqueue(result2);
		}
		foreach (ScheduledLog item in queue)
		{
			_createQueue.Enqueue(item);
		}
		return result;
	}

	private void FlushThreadFunc()
	{
		try
		{
			using IServiceScope serviceScope = _scopeFactory.CreateScope();
			RuntimeDbContext requiredService = serviceScope.ServiceProvider.GetRequiredService<RuntimeDbContext>();
			bool flag = false;
			ScheduledLog result;
			while (_createQueue.TryDequeue(out result))
			{
				requiredService.ScheduledLogs.Add(result);
				flag = true;
			}
			bool flag2 = false;
			ScheduledLog result2;
			while (_updateQueue.TryDequeue(out result2))
			{
				ScheduledLog scheduledLog = requiredService.ScheduledLogs.Find(result2.Id);
				if (scheduledLog == null)
				{
					_logger.LogWarning("Scheduled log with id {Id} not found", result2.Id);
					continue;
				}
				scheduledLog.EndTime = result2.EndTime;
				scheduledLog.Duration = (long)(scheduledLog.EndTime.Value - scheduledLog.StartTime).TotalMilliseconds;
				scheduledLog.Success = result2.Success;
				requiredService.ScheduledLogs.Update(scheduledLog);
				flag2 = true;
			}
			if (flag | flag2)
			{
				SaveChanges(requiredService);
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Flush ScheduledLogs failed.");
		}
	}

	private void SaveChanges(RuntimeDbContext dbContext)
	{
		int num = 0;
		bool flag = false;
		while (!flag)
		{
			num++;
			if (num > 10)
			{
				_logger.LogWarning("计划任务执行日志保存失败，已重试10次，丢弃。");
				break;
			}
			try
			{
				((DbContext)(object)dbContext).SaveChanges();
				flag = true;
			}
			catch (DbUpdateConcurrencyException ex)
			{
				foreach (EntityEntry entry in ex.Entries)
				{
					if (entry.Entity is ScheduledLog)
					{
						PropertyValues currentValues = entry.CurrentValues;
						PropertyValues databaseValues = entry.GetDatabaseValues();
						foreach (IProperty property in currentValues.Properties)
						{
							object value = currentValues[property];
							currentValues[property] = value;
						}
						if (databaseValues != null)
						{
							entry.OriginalValues.SetValues(databaseValues);
						}
						continue;
					}
					throw new NotSupportedException("Don't know how to handle concurrency conflicts for " + entry.Metadata.Name);
				}
			}
		}
	}
}
