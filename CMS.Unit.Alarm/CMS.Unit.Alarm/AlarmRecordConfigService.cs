using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm;

public class AlarmRecordConfigService : IAlarmRecordConfigService
{
	private readonly IAlarmRecordConfigRepository _alarmRecordConfigRepository;

	private readonly IAlarmPointRepository _alarmPointRepository;

	private readonly IAlarmPoint_AlarmTypeRepository _alarmPoint_AlarmTypeRepository;

	private readonly IAlarmTypeRepository _alarmTypeRepository;

	private readonly IAlarmTypeGroupRepository _alarmTypeGropuRepository;

	private readonly IAlarmGroupRepository _alarmGroupRepository;

	private readonly IAlarmLevelRepository _alarmLevelRepository;

	public AlarmRecordConfigService(IAlarmRecordConfigRepository alarmRecordConfigRepository, IAlarmPointRepository alarmPointRepository, IAlarmPoint_AlarmTypeRepository alarmPoint_AlarmTypeRepository, IAlarmTypeRepository alarmTypeRepository, IAlarmGroupRepository alarmGroupRepository, IAlarmLevelRepository alarmLevelRepository, IAlarmTypeGroupRepository alarmTypeGropuRepository)
	{
		_alarmRecordConfigRepository = alarmRecordConfigRepository ?? throw new ArgumentNullException("alarmRecordConfigRepository");
		_alarmPointRepository = alarmPointRepository ?? throw new ArgumentNullException("alarmPointRepository");
		_alarmPoint_AlarmTypeRepository = alarmPoint_AlarmTypeRepository ?? throw new ArgumentNullException("alarmPoint_AlarmTypeRepository");
		_alarmTypeRepository = alarmTypeRepository ?? throw new ArgumentNullException("alarmTypeRepository");
		_alarmGroupRepository = alarmGroupRepository ?? throw new ArgumentNullException("alarmGroupRepository");
		_alarmLevelRepository = alarmLevelRepository ?? throw new ArgumentNullException("alarmLevelRepository");
		_alarmTypeGropuRepository = alarmTypeGropuRepository ?? throw new ArgumentNullException("alarmTypeGropuRepository");
	}

	public async Task<List<AlarmRecordConfigDTO>> AddOrUpdateAsync(List<AlarmRecordConfigDTO> dtos)
	{
		List<AlarmRecordConfigDTO> result = new List<AlarmRecordConfigDTO>();
		foreach (AlarmRecordConfigDTO dto in dtos)
		{
			if (await _alarmPointRepository.FindAsync(dto.AlarmPointId) == null)
			{
				throw new Exception($"AlarmPoint Where Id={dto.AlarmPointId} NotFound");
			}
			AlarmRecordConfig alarmRecordConfig = await _alarmRecordConfigRepository.AsQueryable().FirstOrDefaultAsync((AlarmRecordConfig p) => p.Fid == dto.AlarmPointId);
			if (alarmRecordConfig == null)
			{
				alarmRecordConfig = await _alarmRecordConfigRepository.AddAsync(new AlarmRecordConfig
				{
					Id = Guid.NewGuid(),
					Fid = dto.AlarmPointId,
					Type = AlarmRecordConfigType.Point,
					IsCheck = dto.IsCheck
				});
			}
			else
			{
				alarmRecordConfig.IsCheck = dto.IsCheck;
				alarmRecordConfig = await _alarmRecordConfigRepository.UpdateAsync(alarmRecordConfig);
			}
			result.Add(Cast(alarmRecordConfig));
		}
		return result;
	}

	public async Task<IEnumerable<AlarmRecordConfigDTO>> GetListAsync(Guid? alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword)
	{
		var source = from point in _alarmPointRepository.AsQueryable()
			join mid in _alarmPoint_AlarmTypeRepository.AsQueryable() on point.Id equals mid.AlarmPointID into midTemp
			from mid in midTemp.DefaultIfEmpty()
			join type in _alarmTypeRepository.AsQueryable() on mid.AlarmTypeID equals type.Id into typeTemp
			from type in typeTemp.DefaultIfEmpty()
			select new { point, type };
		if (alarmGroupID.HasValue)
		{
			source = source.Where(p => p.point.GroupID == alarmGroupID);
		}
		if (alarmLevelID.HasValue)
		{
			source = source.Where(p => p.point.LevelID == alarmLevelID);
		}
		if (alarmTypeID.HasValue)
		{
			source = source.Where(p => p.type.Id == alarmTypeID);
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where(p => p.point.Name.Contains(keyword) || p.point.Content.Contains(keyword) || p.point.Expression.Contains(keyword));
		}
		var group = from p in source.ToList()
			group p by p.point.Id;
		IEnumerable<AlarmGroup> allAlarmGroup = await _alarmGroupRepository.GetAllAsync();
		IEnumerable<AlarmLevel> allAlarmLevel = await _alarmLevelRepository.GetAllAsync();
		IEnumerable<AlarmTypeGroup> allAlarmTypeGropu = await _alarmTypeGropuRepository.GetAllAsync();
		IEnumerable<AlarmPoint> alarmPoint = group.Select(p =>
		{
			AlarmPoint temp = p.First().point;
			temp.AlarmGroup = allAlarmGroup.FirstOrDefault((AlarmGroup x) => x.Id == temp.GroupID);
			temp.AlarmLevel = allAlarmLevel.FirstOrDefault((AlarmLevel x) => x.Id == temp.LevelID);
			temp.AlarmTypes = (from x in p
				where x.type != null
				select x.type).ToList();
			temp.AlarmTypes.ForEach((AlarmType alarmType) =>
			{
				alarmType.AlarmTypeGroup = allAlarmTypeGropu.FirstOrDefault((AlarmTypeGroup x) => x.Id == alarmType.GroupID);
			});
			return temp;
		});
		List<AlarmRecordConfig> inner = (await _alarmRecordConfigRepository.GetAllAsync()).ToList();
		return (from point in alarmPoint
			join config in inner on point.Id equals config.Fid into temp
			from config in temp.DefaultIfEmpty()
			select new AlarmRecordConfigDTO
			{
				Id = (config?.Id ?? point.Id),
				AlarmPointId = point.Id,
				AlarmPointName = point.Name,
				GroupID = point.GroupID,
				GroupName = point.AlarmGroup?.Name,
				Content = point.Content,
				Expression = point.Expression,
				LevelID = point.LevelID,
				LevelName = point.AlarmLevel?.Name,
				Delay = point.Delay,
				Remark = point.Remark,
				AlarmTypeNames = point.AlarmTypes.Select((AlarmType x) => x.Name).ToList(),
				AlarmTypes = point.AlarmTypes,
				IsCheck = (config?.IsCheck ?? true)
			}).ToList();
	}

	private AlarmRecordConfigDTO Cast(AlarmRecordConfig input)
	{
		return new AlarmRecordConfigDTO
		{
			Id = input.Id,
			AlarmPointId = input.Fid,
			AlarmPointName = input.AlarmPoint?.Name,
			GroupID = input.AlarmPoint?.GroupID,
			GroupName = input.AlarmPoint?.AlarmGroup?.Name,
			Content = input.AlarmPoint?.Content,
			Expression = input.AlarmPoint?.Expression,
			LevelID = input.AlarmPoint?.LevelID,
			Delay = (input.AlarmPoint?.Delay ?? 0),
			Remark = input.AlarmPoint?.Remark,
			AlarmTypeNames = input.AlarmPoint?.AlarmTypes.Select((AlarmType x) => x.Name).ToList(),
			IsCheck = input.IsCheck
		};
	}
}
