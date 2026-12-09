using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Attributes;
using CMS.Framework.Repository;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm;

public class AlarmLevelService : IAlarmLevelService
{
	private readonly IAlarmLevelRepository _repository;

	private readonly IAlarmPointRepository _alarmPointRepository;

	private readonly IAlarmMultipleLanguageService _alarmMultipleLanguageService;

	public AlarmLevelService(IAlarmLevelRepository repository, IAlarmPointRepository alarmPointRepository, IAlarmMultipleLanguageService alarmMultipleLanguageService)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		_alarmPointRepository = alarmPointRepository ?? throw new ArgumentNullException("alarmPointRepository");
		_alarmMultipleLanguageService = alarmMultipleLanguageService;
	}

	public async Task<IEnumerable<AlarmLevelDTO>> GetListAsync(string? keyword)
	{
		IQueryable<AlarmLevel> source = _repository.AsQueryable();
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where((AlarmLevel p) => p.Name.Contains(keyword));
		}
		return (await source.ToListAsync()).OrderBy((AlarmLevel p) => p.CreateTime).ToList().ConvertAll<AlarmLevelDTO>(Cast);
	}

	[Transactional]
	public async Task<List<AlarmLevelDTO>> AddAsync(List<AlarmLevelDTO> dtos)
	{
		List<AlarmLevelDTO> result = new List<AlarmLevelDTO>();
		if (dtos.Any((AlarmLevelDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmLevel.Name Is Null Or White Space");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmLevelDTO> p) => p.Count() > 1))
		{
			throw new Exception("AlarmLevel.Name Is Duplicate");
		}
		foreach (AlarmLevelDTO dto in dtos)
		{
			if (_repository.AsQueryable().Any((AlarmLevel p) => p.Name == dto.Name))
			{
				throw new Exception("AlarmLevel.Name Is Already Exists");
			}
			AlarmLevel entity = Cast(dto);
			result.Add(Cast(await _repository.AddAsync(entity)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task<List<AlarmLevelDTO>> UpdateAsync(List<AlarmLevelDTO> dtos)
	{
		List<AlarmLevelDTO> result = new List<AlarmLevelDTO>();
		if (dtos.Any((AlarmLevelDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmLevel.Name Is Null Or White Space");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmLevelDTO> p) => p.Count() > 1))
		{
			throw new Exception("AlarmLevel.Name Is Duplicate");
		}
		foreach (AlarmLevelDTO dto in dtos)
		{
			if (!_repository.AsQueryable().Any((AlarmLevel p) => p.Id == dto.Id))
			{
				throw new Exception($"AlarmLevel.Id Where Id={dto.Id} NotFound");
			}
			AlarmLevel existItme = _repository.AsQueryable().FirstOrDefault((AlarmLevel p) => p.Name == dto.Name);
			if (existItme != null && (existItme == null || (!dtos.Any((AlarmLevelDTO p) => p.Id == existItme.Id && p.Name == existItme.Name) && !dtos.Any((AlarmLevelDTO p) => p.Id != existItme.Id && p.Name != existItme.Name))))
			{
				throw new Exception("AlarmLevel.Name Is Already Exists");
			}
			AlarmLevel entity = Cast(dto);
			result.Add(Cast(await _repository.UpdateAsync(entity)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task DeleteAsync(List<Guid> ids)
	{
		List<AlarmLevel> deleteItems = new List<AlarmLevel>();
		foreach (Guid id in ids)
		{
			AlarmLevel entity = await _repository.FindAsync(id);
			if (entity == null)
			{
				throw new KeyNotFoundException($"AlarmLevel Where Id={id} NotFound");
			}
			List<AlarmPoint> source = await (from p in _alarmPointRepository.AsQueryable()
				where p.LevelID == id
				select p).ToListAsync();
			if (source.Any())
			{
				throw new Exception($"【{entity.Name}】 级别已被报警点 【{string.Join(',', source.Select((AlarmPoint p) => p.Name))}】关联，不可删除");
			}
			deleteItems.Add(entity);
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		await _repository.DeleteRangeAsync(deleteItems);
	}

	private AlarmLevelDTO Cast(AlarmLevel input)
	{
		return new AlarmLevelDTO
		{
			Id = input.Id,
			Name = input.Name
		};
	}

	private AlarmLevel Cast(AlarmLevelDTO input)
	{
		return new AlarmLevel
		{
			Id = input.Id,
			Name = input.Name
		};
	}
}
