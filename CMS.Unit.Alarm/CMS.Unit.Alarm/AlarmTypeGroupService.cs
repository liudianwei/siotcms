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

public class AlarmTypeGroupService : IAlarmTypeGroupService
{
	private readonly IAlarmTypeGroupRepository _repository;

	private readonly IAlarmTypeRepository _alarmTypeRepository;

	private readonly IAlarmPoint_AlarmTypeRepository _alarmPoint_AlarmTypeRepository;

	private readonly IAlarmMultipleLanguageService _alarmMultipleLanguageService;

	private readonly IAlarmTableService _alarmTableService;

	public AlarmTypeGroupService(IAlarmTypeGroupRepository repository, IAlarmPoint_AlarmTypeRepository alarmPoint_AlarmTypeRepository, IAlarmTypeRepository alarmTypeRepository, IAlarmMultipleLanguageService alarmMultipleLanguageService, IAlarmTableService alarmTableService)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		_alarmPoint_AlarmTypeRepository = alarmPoint_AlarmTypeRepository ?? throw new ArgumentNullException("alarmPoint_AlarmTypeRepository");
		_alarmTypeRepository = alarmTypeRepository ?? throw new ArgumentNullException("alarmTypeRepository");
		_alarmMultipleLanguageService = alarmMultipleLanguageService;
		_alarmTableService = alarmTableService;
	}

	[Transactional]
	public async Task<List<AlarmTypeGroupDTO>> AddAsync(List<AlarmTypeGroupDTO> dtos)
	{
		List<AlarmTypeGroupDTO> result = new List<AlarmTypeGroupDTO>();
		if (dtos.Any((AlarmTypeGroupDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmTypeGroup.Name Is Null Or White Space");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmTypeGroupDTO> p) => p.Count() > 1))
		{
			throw new Exception("AlarmTypeGroup.Name Is Duplicate");
		}
		foreach (AlarmTypeGroupDTO dto in dtos)
		{
			if (_repository.AsQueryable().Any((AlarmTypeGroup p) => p.Name == dto.Name))
			{
				throw new Exception("AlarmTypeGroup.Name Is Already Exists");
			}
			AlarmTypeGroup alarmTypeGroup = Cast(dto);
			int num = 0;
			if (_repository.AsQueryable().Any())
			{
				num = _repository.AsQueryable().Max((AlarmTypeGroup p) => p.Sort);
			}
			alarmTypeGroup.Sort = num + 5;
			result.Add(Cast(await _repository.AddAsync(alarmTypeGroup)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		await _alarmTableService.MigrationAlarmTable();
		return result;
	}

	[Transactional]
	public async Task<List<AlarmTypeGroupDTO>> UpdateAsync(List<AlarmTypeGroupDTO> dtos)
	{
		List<AlarmTypeGroupDTO> result = new List<AlarmTypeGroupDTO>();
		if (dtos.Any((AlarmTypeGroupDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmTypeGroup.Name Is Null Or White Space");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmTypeGroupDTO> p) => p.Count() > 1))
		{
			throw new Exception("AlarmTypeGroup.Name Is Duplicate");
		}
		foreach (AlarmTypeGroupDTO dto in dtos)
		{
			AlarmTypeGroup alarmTypeGroup = _repository.AsQueryable().FirstOrDefault((AlarmTypeGroup p) => p.Id == dto.Id);
			if (alarmTypeGroup == null)
			{
				throw new Exception($"AlarmTypeGroup.Id Where Id={dto.Id} NotFound");
			}
			AlarmTypeGroup existItme = _repository.AsQueryable().FirstOrDefault((AlarmTypeGroup p) => p.Name == dto.Name);
			if (existItme != null && (existItme == null || (!dtos.Any((AlarmTypeGroupDTO p) => p.Id == existItme.Id && p.Name == existItme.Name) && !dtos.Any((AlarmTypeGroupDTO p) => p.Id != existItme.Id && p.Name != existItme.Name))))
			{
				throw new Exception("AlarmTypeGroup.Name Is Already Exists");
			}
			AlarmTypeGroup alarmTypeGroup2 = Cast(dto);
			alarmTypeGroup2.Sort = alarmTypeGroup.Sort;
			result.Add(Cast(await _repository.UpdateAsync(alarmTypeGroup2)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		await _alarmTableService.MigrationAlarmTable();
		return result;
	}

	[Transactional]
	public async Task DeleteAsync(List<Guid> ids)
	{
		foreach (Guid id in ids)
		{
			AlarmTypeGroup entity = await _repository.FindAsync(id);
			if (entity == null)
			{
				throw new KeyNotFoundException($"AlarmTypeGroup Where Id={id} NotFound");
			}
			IQueryable<AlarmPoint_AlarmType> entities = (from typeGroup in _repository.AsQueryable()
				join type in _alarmTypeRepository.AsQueryable() on typeGroup.Id equals type.GroupID
				join mid in _alarmPoint_AlarmTypeRepository.AsQueryable() on type.Id equals mid.AlarmTypeID
				where typeGroup.Id == id
				select mid).Distinct();
			IQueryable<AlarmType> linkType = (from typeGroup in _repository.AsQueryable()
				join type in _alarmTypeRepository.AsQueryable() on typeGroup.Id equals type.GroupID
				where typeGroup.Id == id
				select type).Distinct();
			await _alarmPoint_AlarmTypeRepository.DeleteRangeAsync(entities);
			await _alarmTypeRepository.DeleteRangeAsync(linkType);
			await _repository.DeleteAsync(entity);
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		await _alarmTableService.MigrationAlarmTable();
	}

	[Transactional]
	public async Task<List<AlarmTypeGroupDTO>> DragAndMoveAsync(Guid alarmTypeGroup, int destinationHigherSort)
	{
		List<AlarmTypeGroup> affected = new List<AlarmTypeGroup>();
		DragAndMove(alarmTypeGroup, destinationHigherSort, ref affected);
		IEnumerable<AlarmTypeGroup> entities = await _repository.UpdateRangeAsync(affected);
		await _alarmTableService.MigrationAlarmTable();
		return entities.Select((AlarmTypeGroup p) => Cast(p)).ToList();
	}

	private void DragAndMove(Guid currentID, int destinationHigherSort, ref List<AlarmTypeGroup> affected)
	{
		AlarmTypeGroup current = _repository.AsQueryable().FirstOrDefault((AlarmTypeGroup p) => p.Id == currentID);
		if (current == null)
		{
			throw new KeyNotFoundException($"AlarmTypeGroup Where Id={currentID} NotFound");
		}
		AlarmTypeGroup alarmTypeGroup = ((destinationHigherSort != -1) ? (from p in _repository.AsQueryable()
			orderby p.Sort
			select p).FirstOrDefault((AlarmTypeGroup p) => p.Sort > destinationHigherSort) : (from p in _repository.AsQueryable()
			orderby p.Sort
			select p).First());
		int num = destinationHigherSort + 1;
		if (!affected.Any((AlarmTypeGroup p) => p.Id == current.Id))
		{
			current.Sort = num;
			affected.Add(current);
		}
		if (alarmTypeGroup != null && alarmTypeGroup.Sort == num)
		{
			DragAndMove(alarmTypeGroup.Id, num, ref affected);
		}
	}

	public async Task<IEnumerable<AlarmTypeGroupDTO>> GetListAsync(string? keyword)
	{
		IQueryable<AlarmTypeGroup> source = _repository.AsQueryable();
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where((AlarmTypeGroup p) => p.Name.Contains(keyword));
		}
		return (await source.ToListAsync()).OrderBy((AlarmTypeGroup p) => p.Sort).ToList().ConvertAll<AlarmTypeGroupDTO>(Cast);
	}

	private AlarmTypeGroupDTO Cast(AlarmTypeGroup input)
	{
		return new AlarmTypeGroupDTO
		{
			Id = input.Id,
			Name = input.Name,
			Sort = input.Sort
		};
	}

	private AlarmTypeGroup Cast(AlarmTypeGroupDTO dto)
	{
		return new AlarmTypeGroup
		{
			Id = dto.Id,
			Name = dto.Name,
			Sort = dto.Sort
		};
	}
}
