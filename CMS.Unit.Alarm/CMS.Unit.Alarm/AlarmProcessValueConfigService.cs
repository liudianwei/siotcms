using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Alarm.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm;

public class AlarmProcessValueConfigService : IAlarmProcessValueConfigService
{
	private readonly IAlarmProcessValueConfigRepository _repository;

	private readonly IAlarmTableService _alarmTableService;

	private readonly IAlarmPointProcessValueRepository _pointProcessValueRepository;

	private static readonly HashSet<string> ReserveNames = new HashSet<string>
	{
		"_id",
		"记录时间",
		AlarmTableConst.报警点ID,
		AlarmTableConst.报警时间,
		AlarmTableConst.恢复时间,
		AlarmTableConst.持续时间,
		AlarmTableConst.持续时间m,
		AlarmTableConst.持续时间h,
		AlarmTableConst.状态,
		AlarmTableConst.报警组,
		AlarmTableConst.报警名称,
		AlarmTableConst.报警信息,
		AlarmTableConst.报警级别,
		AlarmTableConst.报警值,
		AlarmTableConst.备注,
		AlarmTableConst.持续时长
	};

	public AlarmProcessValueConfigService(IAlarmProcessValueConfigRepository repository, IAlarmTableService alarmTableService, IAlarmPointProcessValueRepository pointProcessValueRepository)
	{
		_repository = repository;
		_alarmTableService = alarmTableService;
		_pointProcessValueRepository = pointProcessValueRepository;
	}

	public async Task<IEnumerable<AlarmProcessValueConfigDTO>> GetAllAsync()
	{
		return (await EntityFrameworkQueryableExtensions.ToListAsync(from a in _repository.AsQueryable()
			orderby a.SortOrder
			select a)).Select((AlarmProcessValueConfig a) => new AlarmProcessValueConfigDTO
		{
			Id = a.Id,
			Name = a.Name,
			DataType = a.DataType,
			SortOrder = a.SortOrder
		});
	}

	public async Task<IEnumerable<AlarmProcessValueConfigDTO>> SaveAllAsync(IEnumerable<AlarmProcessValueConfigDTO> dtos)
	{
		List<AlarmProcessValueConfigDTO> dtoList = dtos.ToList();
		ValidateDtos(dtoList);
		List<AlarmProcessValueConfig> insertingEntities = new List<AlarmProcessValueConfig>();
		List<AlarmProcessValueConfig> updatingEntities = new List<AlarmProcessValueConfig>();
		List<AlarmProcessValueConfig> oldEntities = await EntityFrameworkQueryableExtensions.ToListAsync(_repository.AsQueryable());
		foreach (AlarmProcessValueConfigDTO dto in dtoList)
		{
			AlarmProcessValueConfig alarmProcessValueConfig = oldEntities.FirstOrDefault((AlarmProcessValueConfig a) =>
			{
				Guid id = a.Id;
				Guid? id2 = dto.Id;
				return id == id2;
			});
			if (alarmProcessValueConfig == null)
			{
				alarmProcessValueConfig = new AlarmProcessValueConfig
				{
					Id = Guid.NewGuid(),
					Name = dto.Name,
					DataType = ((dto.DataType == FieldType.Unknow) ? FieldType.文本 : dto.DataType),
					SortOrder = dto.SortOrder
				};
				insertingEntities.Add(alarmProcessValueConfig);
				continue;
			}
			alarmProcessValueConfig.Name = dto.Name;
			if (alarmProcessValueConfig.DataType == FieldType.Unknow)
			{
				alarmProcessValueConfig.DataType = dto.DataType;
			}
			alarmProcessValueConfig.SortOrder = dto.SortOrder;
			updatingEntities.Add(alarmProcessValueConfig);
			oldEntities.Remove(alarmProcessValueConfig);
		}
		await _repository.AddRangeAsync(insertingEntities);
		await _repository.UpdateRangeAsync(updatingEntities);
		if (oldEntities.Count > 0)
		{
			List<AlarmPointProcessValue> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _pointProcessValueRepository.AsQueryable()
				where oldEntities.Select((AlarmProcessValueConfig b) => b.Id).Contains(a.ConfigId)
				select a);
			await _pointProcessValueRepository.DeleteRangeAsync(entities);
			await _repository.DeleteRangeAsync(oldEntities);
		}
		await _alarmTableService.MigrationAlarmTable();
		return await GetAllAsync();
	}

	public async Task DeleteManyAsync(IEnumerable<Guid> ids)
	{
		List<AlarmPointProcessValue> entities = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _pointProcessValueRepository.AsQueryable()
			where ids.Contains(a.ConfigId)
			select a);
		await _pointProcessValueRepository.DeleteRangeAsync(entities);
		List<AlarmProcessValueConfig> entities2 = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _repository.AsQueryable()
			where ids.Contains(a.Id)
			select a);
		await _repository.DeleteRangeAsync(entities2);
		await _alarmTableService.MigrationAlarmTable();
	}

	private void ValidateDtos(List<AlarmProcessValueConfigDTO> dtos)
	{
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AlarmProcessValueConfigDTO dto in dtos)
		{
			if (string.IsNullOrWhiteSpace(dto.Name))
			{
				throw new CMSArgumentException("名称不能为空");
			}
			if (!hashSet.Add(dto.Name))
			{
				throw new CMSArgumentException("名称\"" + dto.Name + "\"重复");
			}
			if (ReserveNames.Contains(dto.Name))
			{
				throw new CMSArgumentException("名称\"" + dto.Name + "\"与保留字段名重复");
			}
			num = (dto.SortOrder = num + 1);
		}
		if (dtos.Count > 50)
		{
			throw new CMSArgumentException($"最多只能配置{50}个报警过程值");
		}
	}
}
