using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using CMS.ConfigDb;
using CMS.Framework.Attributes;
using CMS.Framework.DataPipline.Models;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Data.Core.Const;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Models.Dtos;
using CMS.Unit.ScheduledTask.Models.Entities;
using CMS.Unit.ScheduledTask.Models.Enums;
using CMS.Unit.ScheduledTask.Pipelines;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.ScheduledTask.Services;

public class ScheduledTaskService : IScheduledTaskService
{
	private const string TaskNamePrefix = "新建任务-";

	private const string DirectoryNamePrefix = "新建文件夹-";

	private readonly ConfigDbContext _dbContext;

	private readonly IScheduledLogService _scheduledLogService;

	private readonly ITaskExecutor _taskExecutor;

	private readonly ILogger<ScheduledTaskService> _logger;

	private readonly IScheduledTaskPipelineService _pipelineService;

	private readonly IProjectServiceRunner _projectServiceRunner;

	private readonly ILifetimeScope _lifetimeScope;

	public ScheduledTaskService(ConfigDbContext dbContext, IScheduledLogService scheduledLogService, ITaskExecutor taskExecutor, ILogger<ScheduledTaskService> logger, IScheduledTaskPipelineService pipelineService, IProjectServiceRunner projectServiceRunner, ILifetimeScope lifetimeScope)
	{
		_dbContext = dbContext;
		_scheduledLogService = scheduledLogService;
		_taskExecutor = taskExecutor;
		_logger = logger;
		_pipelineService = pipelineService;
		_projectServiceRunner = projectServiceRunner;
		_lifetimeScope = lifetimeScope;
	}

	[Transactional]
	public async Task<TreeNodeDto> CreateEmptyAsync(CreateEmptyNodeDto dto)
	{
		if (dto.TriggerType == TriggerType.Unknown)
		{
			throw new ValidationException("错误的触发类型");
		}
		if (dto.ParentId.HasValue)
		{
			await FindParentAndCheckAsync(dto.ParentId.Value, dto.TriggerType);
		}
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = new CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask();
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask2 = scheduledTask;
		scheduledTask2.Name = await GetNextNameAsync(dto.NodeType);
		scheduledTask.NodeType = dto.NodeType;
		scheduledTask.TriggerType = dto.TriggerType;
		scheduledTask.ParentId = dto.ParentId;
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask3 = scheduledTask;
		scheduledTask3.Sort = await GetNextSortAsync(dto.TriggerType, dto.ParentId);
		scheduledTask.CreateTime = DateTime.Now;
		scheduledTask.UpdateTime = DateTime.Now;
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = scheduledTask;
		_dbContext.ScheduledTasks.Add(entity);
		await _dbContext.SaveChangesAsync();
		return ToTreeNodeDto(entity);
	}

	[Transactional]
	public async Task<TreeNodeDto> CopyAsync(Guid sourceId)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask source = await FindAndCheckAsync(sourceId);
		if (source.NodeType == NodeType.Directory)
		{
			throw new ValidationException("当前节点为文件夹");
		}
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = new CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask();
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask2 = scheduledTask;
		scheduledTask2.Name = await GetNextNameAsync(source.NodeType);
		scheduledTask.NodeType = source.NodeType;
		scheduledTask.TriggerType = source.TriggerType;
		scheduledTask.ParentId = source.ParentId;
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask3 = scheduledTask;
		scheduledTask3.Sort = await GetNextSortAsync(source.TriggerType, source.ParentId);
		scheduledTask.Trigger = source.Trigger;
		scheduledTask.ActionDsl = source.ActionDsl;
		scheduledTask.Enabled = source.Enabled;
		scheduledTask.CreateTime = DateTime.Now;
		scheduledTask.UpdateTime = DateTime.Now;
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = scheduledTask;
		_dbContext.ScheduledTasks.Add(entity);
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entity);
		return ToTreeNodeDto(entity);
	}

	[Transactional]
	public async Task<IList<TreeNodeDto>> ImportAsync(IList<ScheduledTaskDto> dtos)
	{
		List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> entities = new List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask>();
		foreach (ScheduledTaskDto dto in dtos)
		{
			CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = new CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask
			{
				Name = dto.Name,
				NodeType = NodeType.Content,
				TriggerType = dto.TriggerType,
				ParentId = null
			};
			CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask2 = scheduledTask;
			scheduledTask2.Sort = await GetNextSortAsync(dto.TriggerType, null);
			scheduledTask.Trigger = dto.Trigger;
			scheduledTask.ActionDsl = dto.ActionDsl;
			scheduledTask.Enabled = true;
			scheduledTask.CreateTime = DateTime.Now;
			scheduledTask.UpdateTime = DateTime.Now;
			CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = scheduledTask;
			if (await (from x in _dbContext.ScheduledTasks
				where (int)x.NodeType == 1
				where x.Name == entity.Name
				select x).CountAsync() > 0)
			{
				scheduledTask = entity;
				scheduledTask.Name = await GetNextNameAsync(NodeType.Content, entity.Name + "-");
			}
			entities.Add(entity);
		}
		_dbContext.ScheduledTasks.AddRange(entities);
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entities);
		return entities.Select(ToTreeNodeDto).ToList();
	}

	[Transactional]
	public async Task DeleteManyAsync(IList<Guid> ids)
	{
		List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> entities = await _dbContext.ScheduledTasks.Where((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) => ids.Contains(x.Id)).ToListAsync();
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in entities)
		{
			await DeleteAsync(item);
		}
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entities);
	}

	[Transactional]
	public async Task<TreeNodeDto> RenameAsync(Guid id, string name)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = await FindAndCheckAsync(id);
		if (entity.NodeType == NodeType.Content && await (from x in _dbContext.ScheduledTasks
			where (int)x.NodeType == 1
			where x.Id != id
			where x.Name == name
			select x).CountAsync() > 0)
		{
			throw new ValidationException("任务名已存在");
		}
		entity.Name = name;
		entity.UpdateTime = DateTime.Now;
		_dbContext.ScheduledTasks.Update(entity);
		await _dbContext.SaveChangesAsync();
		return ToTreeNodeDto(entity);
	}

	[Transactional]
	public async Task UpdateConfigAsync(UpdateConfigDto dto)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = await FindAndCheckAsync(dto.Id);
		if (entity.NodeType == NodeType.Directory)
		{
			throw new ValidationException("当前节点为文件夹");
		}
		if (entity.TriggerType == TriggerType.Unknown)
		{
			throw new ValidationException("计划任务触发类型不正确");
		}
		switch (entity.TriggerType)
		{
		case TriggerType.定时器:
			ValidateTimerTrigger(dto.Trigger);
			break;
		case TriggerType.定时计划:
			ValidateCronTrigger(dto.Trigger);
			break;
		case TriggerType.变量变化:
			ValidateVariableTrigger(dto.Trigger);
			break;
		case TriggerType.报警事件:
			ValidateAlarmTrigger(dto.Trigger);
			break;
		case TriggerType.外设事件:
			ValidatePeripheralTrigger(dto.Trigger);
			break;
		case TriggerType.服务启动:
			ValidateServiceStartStopTrigger(dto.Trigger);
			break;
		case TriggerType.服务退出:
			ValidateServiceStartStopTrigger(dto.Trigger);
			break;
		}
		entity.Trigger = dto.Trigger;
		entity.ActionDsl = dto.ActionDsl;
		entity.UpdateTime = DateTime.Now;
		_dbContext.ScheduledTasks.Update(entity);
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entity);
	}

	[Transactional]
	public async Task<TreeNodeDto> UpdateEnabledAsync(Guid id, bool enabled)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = await FindAndCheckAsync(id);
		entity.Enabled = enabled;
		entity.UpdateTime = DateTime.Now;
		_dbContext.ScheduledTasks.Update(entity);
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entity);
		return ToTreeNodeDto(entity);
	}

	[Transactional]
	public async Task<TreeNodeDto> UpdateSortAsync(UpdateSortDto dto)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = await FindAndCheckAsync(dto.Id);
		if (dto.ParentId.HasValue)
		{
			await FindParentAndCheckAsync(dto.ParentId.Value, entity.TriggerType);
		}
		if (entity.Sort == dto.Sort && entity.ParentId == dto.ParentId)
		{
			return ToTreeNodeDto(entity);
		}
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in await (from x in _dbContext.ScheduledTasks
			where x.ParentId == dto.ParentId
			where (int)x.TriggerType == (int)entity.TriggerType
			where x.Sort >= dto.Sort
			select x).ToListAsync())
		{
			item.Sort++;
			_dbContext.ScheduledTasks.Update(item);
		}
		entity.ParentId = dto.ParentId;
		entity.Sort = dto.Sort;
		entity.UpdateTime = DateTime.Now;
		_dbContext.ScheduledTasks.Update(entity);
		await _dbContext.SaveChangesAsync();
		return ToTreeNodeDto(entity);
	}

	[Transactional]
	public async Task UpdateSortsAsync(IList<UpdateSortDto> dtos)
	{
		List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> list = await _dbContext.ScheduledTasks.Where((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) => dtos.Select((UpdateSortDto d) => d.Id).Contains(x.Id)).ToListAsync();
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity in list)
		{
			UpdateSortDto updateSortDto = dtos.FirstOrDefault((UpdateSortDto d) => d.Id == entity.Id);
			if (updateSortDto != null)
			{
				entity.Sort = updateSortDto.Sort;
				entity.ParentId = updateSortDto.ParentId;
				entity.UpdateTime = DateTime.Now;
			}
		}
		_dbContext.ScheduledTasks.UpdateRange(list);
		await _dbContext.SaveChangesAsync();
	}

	[Transactional]
	public async Task<TreeNodeDto> MoveAsync(MoveDto dto)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity = await FindAndCheckAsync(dto.Id);
		if (entity.TriggerType == dto.TriggerType)
		{
			return await UpdateSortAsync(dto);
		}
		if (dto.ParentId.HasValue)
		{
			await FindParentAndCheckAsync(dto.ParentId.Value, dto.TriggerType);
		}
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in await (from x in _dbContext.ScheduledTasks
			where x.ParentId == dto.ParentId
			where (int)x.TriggerType == (int)dto.TriggerType
			where x.Sort >= dto.Sort
			select x).ToListAsync())
		{
			item.Sort++;
			_dbContext.ScheduledTasks.Update(item);
		}
		entity.ParentId = dto.ParentId;
		entity.TriggerType = dto.TriggerType;
		entity.Sort = dto.Sort;
		entity.UpdateTime = DateTime.Now;
		entity.Trigger = null;
		_dbContext.ScheduledTasks.Update(entity);
		await _dbContext.SaveChangesAsync();
		await ReloadPipelinesAsync(entity);
		return ToTreeNodeDto(entity);
	}

	public async Task<IList<TreeNodeDto>> GetTreeAsync()
	{
		List<TreeNodeDto> result = new List<TreeNodeDto>();
		Dictionary<TriggerType, List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask>> dictionary = (from x in await _dbContext.ScheduledTasks.ToListAsync()
			group x by x.TriggerType).ToDictionary((IGrouping<TriggerType, CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> x) => x.Key, (IGrouping<TriggerType, CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> x) => x.ToList());
		foreach (TriggerType item in Enum.GetValues(typeof(TriggerType)).Cast<TriggerType>())
		{
			if (item != TriggerType.Unknown)
			{
				TreeNodeDto treeNodeDto = ToTreeNodeDto(item);
				result.Add(treeNodeDto);
				if (dictionary.TryGetValue(item, out var value))
				{
					treeNodeDto.Children = BuildTree(value, null);
				}
			}
		}
		return result;
	}

	public async Task<ScheduledTaskDto> GetAsync(Guid id)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = await FindAndCheckAsync(id);
		if (scheduledTask.NodeType == NodeType.Directory)
		{
			throw new ValidationException("当前节点为文件夹");
		}
		return ToScheduledTaskDto(scheduledTask);
	}

	public async Task<IList<ScheduledTaskDto>> GetListAsync(IList<Guid> ids)
	{
		return (await (from x in _dbContext.ScheduledTasks
			where ids.Contains(x.Id)
			where (int)x.NodeType == 1
			select x).ToListAsync()).Select(ToScheduledTaskDto).ToList();
	}

	public async Task ExecuteQuitingTasksAsync()
	{
		List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> list = await _dbContext.ScheduledTasks.Where((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) => (int)x.NodeType == 1 && (int)x.TriggerType == 7 && x.Enabled).ToListAsync();
		if (list.Count == 0)
		{
			return;
		}
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in list)
		{
			await ExecuteTask(item);
		}
	}

	private async Task ExecuteTask(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity)
	{
		if (string.IsNullOrWhiteSpace(entity.ActionDsl))
		{
			_logger.LogWarning("计划任务{}的动作DSL为，跳过", entity.Id);
			return;
		}
		Guid logId = Guid.NewGuid();
		bool success = true;
		await _scheduledLogService.CreateAsync(logId, entity.Id, DateTime.Now);
		try
		{
			await _taskExecutor.ExecuteAsync(entity.Id, entity.ActionDsl);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "执行计划任务{TaskId}失败", entity.Id);
			success = false;
		}
		await _scheduledLogService.UpdateAsync(logId, DateTime.Now, success);
		DebugDataProcessingUnitConfig debugDataProcessingUnitConfig = new DebugDataProcessingUnitConfig(Guid.NewGuid().ToString(), entity.Id, $"{entity.TriggerType}->{entity.Name}", entity.TriggerType.GetHashCode());
		NamedParameter namedParameter = new NamedParameter("config", debugDataProcessingUnitConfig);
		DebugDataProcessingUnit unit = (DebugDataProcessingUnit)_lifetimeScope.Resolve(debugDataProcessingUnitConfig.HandlerType, namedParameter);
		List<DataDebugCreateDto> dataDebugAddDTOs = new List<DataDebugCreateDto>();
		List<EventDebugCreateDto> eventDebugAddDTOs = new List<EventDebugCreateDto>();
		await unit.ProcessAsync(_taskExecutor.Tracks, dataDebugAddDTOs, eventDebugAddDTOs);
		await unit.SendAsync(dataDebugAddDTOs, eventDebugAddDTOs);
	}

	private async Task<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> FindAndCheckAsync(Guid id)
	{
		return (await _dbContext.ScheduledTasks.FindAsync(id)) ?? throw new ValidationException("节点不存在");
	}

	private async Task FindParentAndCheckAsync(Guid parentId, TriggerType triggerType)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = (await _dbContext.ScheduledTasks.FindAsync(parentId)) ?? throw new ValidationException("父节点不存在");
		if (scheduledTask.NodeType != NodeType.Directory)
		{
			throw new ValidationException("父节点不为文件夹");
		}
		if (scheduledTask.TriggerType != triggerType)
		{
			throw new ValidationException("父节点触发类型与当前触发类型不一致");
		}
	}

	private IList<TreeNodeDto> BuildTree(List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> entities, Guid? parentId)
	{
		List<TreeNodeDto> list = new List<TreeNodeDto>();
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in (from x in entities.Where((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) =>
			{
				Guid? parentId2 = x.ParentId;
				Guid? guid = parentId;
				if (parentId2.HasValue != guid.HasValue)
				{
					return false;
				}
				return !parentId2.HasValue || parentId2.GetValueOrDefault() == guid.GetValueOrDefault();
			})
			orderby x.Sort
			select x).ToList())
		{
			TreeNodeDto treeNodeDto = ToTreeNodeDto(item);
			list.Add(treeNodeDto);
			if (item.NodeType == NodeType.Directory)
			{
				treeNodeDto.Children = BuildTree(entities, item.Id);
			}
		}
		return list;
	}

	private TreeNodeDto ToTreeNodeDto(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity)
	{
		return new TreeNodeDto
		{
			Id = entity.Id.ToString(),
			Name = entity.Name,
			NodeType = entity.NodeType,
			TriggerType = entity.TriggerType,
			Enabled = entity.Enabled,
			Sort = entity.Sort
		};
	}

	private TreeNodeDto ToTreeNodeDto(TriggerType triggerType)
	{
		TreeNodeDto treeNodeDto = new TreeNodeDto();
		int num = (int)triggerType;
		treeNodeDto.Id = num.ToString();
		treeNodeDto.Name = triggerType.ToString();
		treeNodeDto.NodeType = NodeType.Directory;
		treeNodeDto.TriggerType = triggerType;
		treeNodeDto.Enabled = true;
		treeNodeDto.Sort = (int)triggerType;
		return treeNodeDto;
	}

	private ScheduledTaskDto ToScheduledTaskDto(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity)
	{
		return new ScheduledTaskDto
		{
			Id = entity.Id,
			Name = entity.Name,
			TriggerType = entity.TriggerType,
			Trigger = entity.Trigger,
			ActionDsl = (entity.ActionDsl ?? string.Empty)
		};
	}

	private async Task<int> GetNextSortAsync(TriggerType triggerType, Guid? parentId)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = await (from x in _dbContext.ScheduledTasks
			where x.ParentId == parentId
			where (int)x.TriggerType == (int)triggerType
			orderby x.Sort descending
			select x).FirstOrDefaultAsync();
		return (scheduledTask == null) ? 1 : (scheduledTask.Sort + 1);
	}

	private async Task<string> GetNextNameAsync(NodeType nodeType)
	{
		string namePrefix = ((nodeType == NodeType.Directory) ? "新建文件夹-" : "新建任务-");
		return await GetNextNameAsync(nodeType, namePrefix);
	}

	private async Task<string> GetNextNameAsync(NodeType nodeType, string namePrefix)
	{
		List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> list = await (from x in _dbContext.ScheduledTasks
			where (int)x.NodeType == (int)nodeType
			where x.Name.StartsWith(namePrefix)
			select x).ToListAsync();
		if (list.Count == 0)
		{
			return namePrefix + "1";
		}
		List<int> list2 = new List<int>();
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in list)
		{
			if (int.TryParse(item.Name.Substring(namePrefix.Length), out var result))
			{
				list2.Add(result);
			}
		}
		if (list2.Count == 0)
		{
			return namePrefix + "1";
		}
		return namePrefix + (list2.Max() + 1);
	}

	private async Task DeleteAsync(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity)
	{
		_dbContext.ScheduledTasks.Remove(entity);
		if (entity.NodeType != NodeType.Directory)
		{
			return;
		}
		foreach (CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask item in await _dbContext.ScheduledTasks.Where((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) => x.ParentId == entity.Id).ToListAsync())
		{
			await DeleteAsync(item);
		}
	}

	private void ValidateTimerTrigger(ScheduledTrigger trigger)
	{
		if (trigger.FrequencyUnit != TimeUnit.毫秒 && trigger.FrequencyUnit != TimeUnit.秒 && trigger.FrequencyUnit != TimeUnit.分 && trigger.FrequencyUnit != TimeUnit.时 && trigger.FrequencyUnit != TimeUnit.日)
		{
			throw new ValidationException("错误的重复频率单位");
		}
		if (trigger.FrequencyValue <= 0)
		{
			throw new ValidationException("重复频率值必须大于0");
		}
		if (trigger.FrequencyUnit == TimeUnit.毫秒 && trigger.FrequencyValue < 100)
		{
			throw new ValidationException("重复频率不能小于100毫秒");
		}
		if (trigger.DesignatedTimeCheck)
		{
			string? designatedTime = trigger.DesignatedTime;
			if (string.IsNullOrWhiteSpace(designatedTime))
			{
				throw new ValidationException("指定时刻不能为空");
			}
			if (!IsValidTimeFormat(designatedTime))
			{
				throw new ValidationException("指定时刻格式错误");
			}
		}
		if (trigger.MatchAll && string.IsNullOrWhiteSpace(trigger.Condition))
		{
			throw new ValidationException("勾选同时满足条件时，条件表达式不能为空");
		}
		if (!trigger.MatchAll)
		{
			trigger.Condition = null;
		}
		trigger.ConditionDetail = ConditionDetail.Unknow;
		trigger.SpecifiedTime = null;
		trigger.SpecifiedDays = null;
		trigger.LastDayOfMonth = false;
		trigger.AlarmPointIds = null;
		trigger.AlarmState = null;
		trigger.AlarmMatchMode = null;
		trigger.PeripheralForceRequests = null;
		trigger.PeripheralState = null;
		trigger.FrequencyCheck = false;
		trigger.FrequencyType = FrequencyType.Unknown;
		trigger.FrequencyTimes = 0;
		trigger.FrequencyEndCheck = false;
		trigger.FrequencyEndCondition = null;
		trigger.InitOnStart = false;
	}

	private void ValidateCronTrigger(ScheduledTrigger trigger)
	{
		if (trigger.FrequencyUnit != TimeUnit.日 && trigger.FrequencyUnit != TimeUnit.周 && trigger.FrequencyUnit != TimeUnit.月)
		{
			throw new ValidationException("错误的重复频率单位");
		}
		if (trigger.FrequencyValue <= 0)
		{
			throw new ValidationException("间隔时间必须大于0");
		}
		if (string.IsNullOrEmpty(trigger.SpecifiedTime))
		{
			throw new ValidationException("指定时间不能为空");
		}
		string[] array = trigger.SpecifiedTime.Split(':');
		if (array.Length != 3)
		{
			throw new ValidationException("指定时间格式错误");
		}
		if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2) || !int.TryParse(array[2], out var result3))
		{
			throw new ValidationException("指定时间格式错误");
		}
		if (result < 0 || result > 23)
		{
			throw new ValidationException("指定时间格式错误");
		}
		if (result2 < 0 || result2 > 59)
		{
			throw new ValidationException("指定时间格式错误");
		}
		if (result3 < 0 || result3 > 59)
		{
			throw new ValidationException("指定时间格式错误");
		}
		if (trigger.FrequencyUnit == TimeUnit.周)
		{
			if (trigger.SpecifiedDays == null || trigger.SpecifiedDays.Length == 0)
			{
				throw new ValidationException("指定日期不能为空");
			}
			if (trigger.SpecifiedDays.Length > 7)
			{
				throw new ValidationException("指定日期不能超过7天");
			}
			int[] specifiedDays = trigger.SpecifiedDays;
			foreach (int num in specifiedDays)
			{
				if (num < 1 || num > 7)
				{
					throw new ValidationException("指定日期格式错误");
				}
			}
		}
		if (trigger.FrequencyUnit == TimeUnit.月)
		{
			if (!trigger.LastDayOfMonth && (trigger.SpecifiedDays == null || trigger.SpecifiedDays.Length == 0))
			{
				throw new ValidationException("指定日期不能为空");
			}
			if (trigger.SpecifiedDays != null)
			{
				if (trigger.SpecifiedDays.Length > 31)
				{
					throw new ValidationException("指定日期不能超过31天");
				}
				int[] specifiedDays = trigger.SpecifiedDays;
				foreach (int num2 in specifiedDays)
				{
					if (num2 < 1 || num2 > 31)
					{
						throw new ValidationException("指定日期格式错误");
					}
				}
			}
		}
		trigger.DesignatedTimeCheck = false;
		trigger.DesignatedTime = null;
		trigger.MatchAll = false;
		trigger.Condition = null;
		trigger.ConditionDetail = ConditionDetail.Unknow;
		trigger.AlarmPointIds = null;
		trigger.AlarmState = null;
		trigger.AlarmMatchMode = null;
		trigger.PeripheralForceRequests = null;
		trigger.PeripheralState = null;
		trigger.FrequencyCheck = false;
		trigger.FrequencyType = FrequencyType.Unknown;
		trigger.FrequencyTimes = 0;
		trigger.FrequencyEndCheck = false;
		trigger.FrequencyEndCondition = null;
		trigger.InitOnStart = false;
	}

	private void ValidateFrequency(ScheduledTrigger trigger)
	{
		if (!trigger.FrequencyCheck)
		{
			return;
		}
		if (trigger.FrequencyType == FrequencyType.Unknown)
		{
			throw new ValidationException("错误的重复类型");
		}
		if (trigger.FrequencyType == FrequencyType.按次重复 && trigger.FrequencyTimes <= 0)
		{
			throw new ValidationException("执行次数必须大于0");
		}
		if (trigger.FrequencyType == FrequencyType.按频率重复 || trigger.FrequencyType == FrequencyType.按次重复)
		{
			if (trigger.FrequencyUnit != TimeUnit.毫秒 && trigger.FrequencyUnit != TimeUnit.秒 && trigger.FrequencyUnit != TimeUnit.分 && trigger.FrequencyUnit != TimeUnit.时)
			{
				throw new ValidationException("错误的重复频率单位");
			}
			if (trigger.FrequencyValue <= 0)
			{
				throw new ValidationException("重复频率值必须大于0");
			}
			if (trigger.FrequencyUnit == TimeUnit.毫秒 && trigger.FrequencyValue < 100)
			{
				throw new ValidationException("重复频率不能小于100毫秒");
			}
		}
		if (trigger.FrequencyType != FrequencyType.按次重复)
		{
			trigger.FrequencyTimes = 0;
		}
	}

	private void ValidateVariableTrigger(ScheduledTrigger trigger)
	{
		if (string.IsNullOrEmpty(trigger.Condition))
		{
			throw new ValidationException("触发动作表达式不能为空");
		}
		if (trigger.ConditionDetail == ConditionDetail.Unknow)
		{
			throw new ValidationException("触发动作表达式变化类型不能为未知");
		}
		if (trigger.ConditionDetail == ConditionDetail.真假变化 || trigger.ConditionDetail == ConditionDetail.值变化)
		{
			trigger.FrequencyCheck = false;
		}
		ValidateFrequency(trigger);
		trigger.DesignatedTimeCheck = false;
		trigger.DesignatedTime = null;
		trigger.MatchAll = false;
		trigger.SpecifiedTime = null;
		trigger.SpecifiedDays = null;
		trigger.LastDayOfMonth = false;
		trigger.AlarmPointIds = null;
		trigger.AlarmState = null;
		trigger.AlarmMatchMode = null;
		trigger.PeripheralForceRequests = null;
		trigger.PeripheralState = null;
	}

	private void ValidateAlarmTrigger(ScheduledTrigger trigger)
	{
		if (!trigger.AlarmState.HasValue)
		{
			throw new ValidationException("报警类型不能为空");
		}
		if (!trigger.AlarmMatchMode.HasValue)
		{
			throw new ValidationException("报警匹配模式不能为空");
		}
		if (trigger.AlarmPointIds == null || trigger.AlarmPointIds.Count == 0)
		{
			throw new ValidationException("报警点不能为空");
		}
		if (trigger.AlarmState == AlarmTriggerState.Inactive)
		{
			trigger.InitOnStart = false;
			trigger.FrequencyCheck = false;
		}
		else
		{
			trigger.AlarmMatchMode = MatchMode.Any;
		}
		ValidateFrequency(trigger);
		trigger.DesignatedTimeCheck = false;
		trigger.DesignatedTime = null;
		trigger.MatchAll = false;
		trigger.Condition = null;
		trigger.ConditionDetail = ConditionDetail.Unknow;
		trigger.SpecifiedTime = null;
		trigger.SpecifiedDays = null;
		trigger.LastDayOfMonth = false;
		trigger.PeripheralForceRequests = null;
		trigger.PeripheralState = null;
	}

	private void ValidatePeripheralTrigger(ScheduledTrigger trigger)
	{
		if (!trigger.PeripheralState.HasValue)
		{
			throw new ValidationException("外设事件类型不能为空");
		}
		if (trigger.PeripheralForceRequests == null || trigger.PeripheralForceRequests.Count == 0)
		{
			throw new ValidationException("外设事件不能为空");
		}
		ValidateFrequency(trigger);
		trigger.DesignatedTimeCheck = false;
		trigger.DesignatedTime = null;
		trigger.MatchAll = false;
		trigger.Condition = null;
		trigger.ConditionDetail = ConditionDetail.Unknow;
		trigger.SpecifiedTime = null;
		trigger.SpecifiedDays = null;
		trigger.LastDayOfMonth = false;
		trigger.AlarmPointIds = null;
		trigger.AlarmState = null;
		trigger.AlarmMatchMode = null;
	}

	private void ValidateServiceStartStopTrigger(ScheduledTrigger trigger)
	{
		trigger.DesignatedTimeCheck = false;
		trigger.DesignatedTime = null;
		trigger.MatchAll = false;
		trigger.Condition = null;
		trigger.ConditionDetail = ConditionDetail.Unknow;
		trigger.SpecifiedTime = null;
		trigger.SpecifiedDays = null;
		trigger.LastDayOfMonth = false;
		trigger.AlarmPointIds = null;
		trigger.AlarmState = null;
		trigger.AlarmMatchMode = null;
		trigger.PeripheralForceRequests = null;
		trigger.PeripheralState = null;
		trigger.FrequencyCheck = false;
		trigger.FrequencyType = FrequencyType.Unknown;
		trigger.FrequencyTimes = 0;
		trigger.FrequencyEndCheck = false;
		trigger.FrequencyEndCondition = null;
		trigger.InitOnStart = false;
	}

	private async Task ReloadPipelinesAsync(List<CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask> entities)
	{
		CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask scheduledTask = entities.FirstOrDefault((CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask x) => x.TriggerType != TriggerType.服务退出);
		if (scheduledTask != null)
		{
			await ReloadPipelinesAsync(scheduledTask);
		}
	}

	private async Task ReloadPipelinesAsync(CMS.Unit.ScheduledTask.Models.Entities.ScheduledTask entity)
	{
		if (entity.TriggerType != TriggerType.服务退出)
		{
			ProjectServiceState? projectServiceState = await _projectServiceRunner.GetServiceState("Pedestal_ScheduledTask");
			if (projectServiceState.HasValue && projectServiceState == ProjectServiceState.Started)
			{
				await _pipelineService.ClearAsync();
				await _pipelineService.InitializeAsync();
			}
		}
	}

	private static bool IsValidTimeFormat(string? input)
	{
		if (input == null || input.Length != 8)
		{
			return false;
		}
		if (input[2] != ':' || input[5] != ':')
		{
			return false;
		}
		string[] array = input.Split(':');
		if (array.Length != 3)
		{
			return false;
		}
		if (array[0].Length != 2 || array[1].Length != 2 || array[2].Length != 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2) || !int.TryParse(array[2], out var result3))
		{
			return false;
		}
		if (result >= 0 && result <= 23 && result2 >= 0 && result2 <= 59 && result3 >= 0)
		{
			return result3 <= 59;
		}
		return false;
	}
}
