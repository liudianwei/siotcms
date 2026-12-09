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

public class AlarmTypeService : IAlarmTypeService
{
	private readonly IAlarmTypeRepository _repository;

	private readonly IAlarmTypeGroupRepository _alarmTypeGroupRepository;

	private readonly IAlarmPoint_AlarmTypeRepository _alarmPoint_AlarmTypeRepository;

	private readonly IAlarmMultipleLanguageService _alarmMultipleLanguageService;

	public AlarmTypeService(IAlarmTypeRepository repository, IAlarmTypeGroupRepository alarmTypeGroupRepository, IAlarmPoint_AlarmTypeRepository alarmPoint_AlarmTypeRepository, IAlarmMultipleLanguageService alarmMultipleLanguageService)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		_alarmTypeGroupRepository = alarmTypeGroupRepository ?? throw new ArgumentNullException("alarmTypeGroupRepository");
		_alarmPoint_AlarmTypeRepository = alarmPoint_AlarmTypeRepository ?? throw new ArgumentNullException("alarmPoint_AlarmTypeRepository");
		_alarmMultipleLanguageService = alarmMultipleLanguageService;
	}

	public async Task<IEnumerable<AlarmTypeDTO>> GetListAsync(Guid? groupID, string? keyword)
	{
		IQueryable<AlarmType> source = _repository.AsQueryable();
		if (groupID.HasValue)
		{
			source = source.Where((AlarmType p) => p.GroupID == groupID);
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where((AlarmType p) => p.Name.Contains(keyword));
		}
		List<AlarmType> result = await source.ToListAsync();
		IEnumerable<AlarmTypeGroup> allGroup = await _alarmTypeGroupRepository.GetAllAsync();
		result.ForEach((AlarmType p) =>
		{
			p.AlarmTypeGroup = allGroup.FirstOrDefault((AlarmTypeGroup x) => x.Id == p.GroupID);
		});
		return result.OrderBy((AlarmType p) => p.CreateTime).ToList().ConvertAll<AlarmTypeDTO>(Cast);
	}

	[Transactional]
	public async Task<List<AlarmTypeDTO>> AddAsync(List<AlarmTypeDTO> dtos)
	{
		List<AlarmTypeDTO> result = new List<AlarmTypeDTO>();
		if (dtos.Any((AlarmTypeDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmType.Name Is Null Or White Space");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmTypeDTO> p) => p.Count() > 1))
		{
			throw new Exception("AlarmType.Name Is Duplicate");
		}
		List<AlarmType> existTypes = _repository.AsQueryable().ToList();
		foreach (AlarmTypeDTO dto in dtos)
		{
			if (existTypes.Any((AlarmType p) => p.Name == dto.Name && p.GroupID == dto.GroupID))
			{
				throw new Exception("存在相同名称 " + dto.Name + ", 请重新修改");
			}
			if (await _alarmTypeGroupRepository.FindAsync(dto.GroupID) == null)
			{
				throw new Exception($"AlarmType Where GroupID={dto.GroupID} NotFound");
			}
			AlarmType entity = Cast(dto);
			result.Add(Cast(await _repository.AddAsync(entity)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task<List<AlarmTypeDTO>> UpdateAsync(List<AlarmTypeDTO> dtos)
	{
		List<AlarmTypeDTO> result = new List<AlarmTypeDTO>();
		if (dtos.Any((AlarmTypeDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("AlarmType.Name Is Null Or White Space");
		}
		List<AlarmType> existTypes = _repository.AsQueryable().ToList();
		foreach (AlarmTypeDTO dto in dtos)
		{
			if (!existTypes.Any((AlarmType p) => p.Id == dto.Id))
			{
				throw new Exception($"AlarmType.Id Where Id={dto.Id} NotFound");
			}
			if (existTypes.FirstOrDefault((AlarmType p) => p.Name == dto.Name && p.GroupID == dto.GroupID) != null)
			{
				throw new Exception("存在相同名称 " + dto.Name + ", 请重新修改");
			}
			if (await _alarmTypeGroupRepository.FindAsync(dto.GroupID) == null)
			{
				throw new Exception($"AlarmType Where GroupID={dto.GroupID} NotFound");
			}
			AlarmType entity = Cast(dto);
			result.Add(Cast(await _repository.UpdateAsync(entity)));
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task DeleteAsync(List<Guid> ids)
	{
		foreach (Guid id in ids)
		{
			AlarmType entity = await _repository.FindAsync(id);
			if (entity == null)
			{
				throw new KeyNotFoundException($"AlarmType Where Id={id} NotFound");
			}
			IQueryable<AlarmPoint_AlarmType> entities = (from type in _repository.AsQueryable()
				join mid in _alarmPoint_AlarmTypeRepository.AsQueryable() on type.Id equals mid.AlarmTypeID
				where type.Id == id
				select mid).Distinct();
			await _alarmPoint_AlarmTypeRepository.DeleteRangeAsync(entities);
			await _repository.DeleteAsync(entity);
			await _alarmMultipleLanguageService.SyncOriginalsAsync();
		}
	}

	private AlarmTypeDTO Cast(AlarmType input)
	{
		return new AlarmTypeDTO
		{
			Id = input.Id,
			GroupID = input.GroupID,
			Name = input.Name,
			GroupName = input.AlarmTypeGroup?.Name
		};
	}

	private AlarmType Cast(AlarmTypeDTO dto)
	{
		return new AlarmType
		{
			Id = dto.Id,
			GroupID = dto.GroupID,
			Name = dto.Name
		};
	}
}
