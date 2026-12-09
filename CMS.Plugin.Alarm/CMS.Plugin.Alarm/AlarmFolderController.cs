using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Plugin.Alarm;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class AlarmFolderController : ControllerBase
{
	public class DeleteRequest
	{
		public Guid Id { get; set; }

		public AlarmFolderTreeType Type { get; set; }
	}

	private readonly IAlarmFolderRepository _alarmFolderRepository;

	private readonly IAlarmGroupRepository _alarmGroupRepository;

	private readonly IAlarmPointService _alarmPointService;

	private readonly IAlarmMultipleLanguageService _alarmMultipleLanguageService;

	public AlarmFolderController(IAlarmFolderRepository alarmFolderRepository, IAlarmGroupRepository alarmGroupRepository, IAlarmPointService alarmPointService, IAlarmMultipleLanguageService alarmMultipleLanguageService)
	{
		_alarmFolderRepository = alarmFolderRepository ?? throw new ArgumentNullException("alarmFolderRepository");
		_alarmGroupRepository = alarmGroupRepository ?? throw new ArgumentNullException("alarmGroupRepository");
		_alarmPointService = alarmPointService ?? throw new ArgumentNullException("alarmPointService");
		_alarmMultipleLanguageService = alarmMultipleLanguageService;
	}

	/// <summary>
	/// 查询报警组树
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(AlarmFolderTreeDTO), 200)]
	public async Task<IActionResult> GetTree()
	{
		List<AlarmFolderTreeDTO> result = new List<AlarmFolderTreeDTO>();
		foreach (AlarmFolder item in await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmFolderRepository.AsQueryable()
			orderby p.Sort
			where p.ParentId == null
			select p))
		{
			AlarmFolderTreeDTO folderDTO = Cast(item);
			await GeneFolderTreeAsync(folderDTO);
			result.Add(folderDTO);
		}
		(await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmGroupRepository.AsQueryable()
			orderby p.Sort
			where p.FolderID == null
			select p)).ForEach((AlarmGroup p) =>
		{
			result.Add(Cast(p));
		});
		return Ok(result);
	}

	/// <summary>
	/// 新增报警组/文件夹
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	/// <exception cref="T:System.NotSupportedException"></exception>
	[HttpPost]
	[ProducesResponseType(typeof(AlarmFolderTreeDTO), 200)]
	public async Task<IActionResult> Add(AlarmFolderTreeDTO dto)
	{
		if (string.IsNullOrWhiteSpace(dto.Name))
		{
			return BadRequest("AlarmFolderTreeDTO.Name Is Null Or WhiteSpace");
		}
		int maxSort = await GetMaxSortAsync(dto.ParentId);
		AlarmFolderTreeDTO value;
		switch (dto.NodeType)
		{
		case AlarmFolderTreeType.Folder:
		{
			if (await _alarmFolderRepository.AsQueryable().AnyAsync((AlarmFolder p) => p.Name == dto.Name))
			{
				return BadRequest("AlarmFolder.Name Is Already Exists");
			}
			bool flag = dto.ParentId.HasValue;
			if (flag)
			{
				flag = await _alarmFolderRepository.FindAsync(dto.ParentId) == null;
			}
			if (flag)
			{
				return BadRequest($"AlarmFolder Where ParentId={dto.ParentId} NotFound");
			}
			value = Cast(await _alarmFolderRepository.AddAsync(new AlarmFolder
			{
				Id = Guid.NewGuid(),
				ParentId = dto.ParentId,
				Name = dto.Name,
				Sort = maxSort + 1
			}));
			break;
		}
		case AlarmFolderTreeType.Group:
		{
			if (await _alarmGroupRepository.AsQueryable().AnyAsync((AlarmGroup p) => p.Name == dto.Name))
			{
				return BadRequest("AlarmGroup.Name Is Already Exists");
			}
			bool flag = dto.ParentId.HasValue;
			if (flag)
			{
				flag = await _alarmFolderRepository.FindAsync(dto.ParentId) == null;
			}
			if (flag)
			{
				return BadRequest($"AlarmGroup Where ParentId={dto.ParentId} NotFound");
			}
			AlarmGroup group = await _alarmGroupRepository.AddAsync(new AlarmGroup
			{
				Id = Guid.NewGuid(),
				FolderID = dto.ParentId,
				Name = dto.Name,
				Sort = maxSort + 1
			});
			await _alarmMultipleLanguageService.SyncOriginalsAsync();
			value = Cast(group);
			break;
		}
		default:
			throw new NotSupportedException($"AlarmFolderTreeDTO.Type = {dto.NodeType}");
		}
		return Ok(value);
	}

	/// <summary>
	/// 更新报警组/文件夹
	/// </summary>
	/// <param name="dto"></param>
	/// <returns></returns>
	/// <exception cref="T:System.NotSupportedException"></exception>
	[HttpPut]
	[ProducesResponseType(typeof(AlarmFolderTreeDTO), 200)]
	public async Task<IActionResult> Update(AlarmFolderTreeDTO dto)
	{
		if (dto.Id == Guid.Empty)
		{
			return BadRequest("AlarmFolderTreeDTO.Id Is Null");
		}
		if (string.IsNullOrWhiteSpace(dto.Name))
		{
			return BadRequest("AlarmFolderTreeDTO.Name Is Null Or WhiteSpace");
		}
		AlarmFolderTreeDTO value;
		switch (dto.NodeType)
		{
		case AlarmFolderTreeType.Folder:
		{
			AlarmFolder matchFolder = await _alarmFolderRepository.FindAsync(dto.Id);
			if (matchFolder == null)
			{
				return BadRequest($"AlarmFolder Where Id={dto.Id} NotFound");
			}
			if (await _alarmFolderRepository.AsQueryable().AnyAsync((AlarmFolder p) => p.Name == dto.Name))
			{
				return BadRequest("AlarmFolder.Name Is Already Exists");
			}
			bool flag = dto.ParentId.HasValue;
			if (flag)
			{
				flag = await _alarmFolderRepository.FindAsync(dto.ParentId) == null;
			}
			if (flag)
			{
				return BadRequest($"AlarmFolder Where ParentId={dto.ParentId} NotFound");
			}
			matchFolder.Name = dto.Name;
			value = Cast(await _alarmFolderRepository.UpdateAsync(matchFolder));
			break;
		}
		case AlarmFolderTreeType.Group:
		{
			AlarmGroup matchGroup = await _alarmGroupRepository.FindAsync(dto.Id);
			if (matchGroup == null)
			{
				return BadRequest($"AlarmGroup Where Id={dto.Id} NotFound");
			}
			if (await _alarmGroupRepository.AsQueryable().AnyAsync((AlarmGroup p) => p.Name == dto.Name))
			{
				return BadRequest("AlarmGroup.Name Is Already Exists");
			}
			bool flag = dto.ParentId.HasValue;
			if (flag)
			{
				flag = await _alarmFolderRepository.FindAsync(dto.ParentId) == null;
			}
			if (flag)
			{
				return BadRequest($"AlarmGroup Where ParentId={dto.ParentId} NotFound");
			}
			matchGroup.Name = dto.Name;
			AlarmGroup group = await _alarmGroupRepository.UpdateAsync(matchGroup);
			await _alarmMultipleLanguageService.SyncOriginalsAsync();
			value = Cast(group);
			break;
		}
		default:
			throw new NotSupportedException($"AlarmFolderTreeDTO.Type = {dto.NodeType}");
		}
		return Ok(value);
	}

	/// <summary>
	/// 删除报警组/文件夹
	/// </summary>
	/// <param name="id">报警组/文件夹ID</param>
	/// <param name="type">节点类型（报警组/文件夹）</param>
	/// <returns></returns>
	/// <exception cref="T:System.NotSupportedException"></exception>
	[HttpDelete]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Delete(DeleteRequest req)
	{
		List<AlarmFolder> folders = new List<AlarmFolder>();
		List<AlarmGroup> groups = new List<AlarmGroup>();
		FoundPreDeleteItems(req.Id, req.Type, ref folders, ref groups);
		if (folders.Any())
		{
			await _alarmFolderRepository.DeleteRangeAsync(folders);
		}
		if (groups.Any())
		{
			await _alarmGroupRepository.DeleteRangeAsync(groups);
			await _alarmMultipleLanguageService.SyncOriginalsAsync();
		}
		IEnumerable<AlarmPoint> source = await _alarmPointService.GetListAsync();
		List<Guid> deleteGroupIds = groups.Select((AlarmGroup p) => p.Id).ToList();
		List<Guid> id = (from p in source
			where deleteGroupIds.Contains(p.GroupID)
			select p.Id).ToList();
		await _alarmPointService.DeleteAsync(id);
		return Ok("Delete Success");
	}

	private void FoundPreDeleteItems(Guid id, AlarmFolderTreeType type, ref List<AlarmFolder> folders, ref List<AlarmGroup> groups)
	{
		switch (type)
		{
		case AlarmFolderTreeType.Folder:
		{
			AlarmFolder fEntity = _alarmFolderRepository.Find(id);
			if (fEntity == null)
			{
				throw new Exception($"AlarmFolder Where Id={id} NotFound");
			}
			folders.Add(fEntity);
			foreach (AlarmFolder item in (from p in _alarmFolderRepository.AsQueryable()
				where p.ParentId == fEntity.Id
				select p).ToList())
			{
				FoundPreDeleteItems(item.Id, AlarmFolderTreeType.Folder, ref folders, ref groups);
			}
			{
				foreach (AlarmGroup item2 in (from p in _alarmGroupRepository.AsQueryable()
					where p.FolderID == fEntity.Id
					select p).ToList())
				{
					FoundPreDeleteItems(item2.Id, AlarmFolderTreeType.Group, ref folders, ref groups);
				}
				break;
			}
		}
		case AlarmFolderTreeType.Group:
		{
			AlarmGroup alarmGroup = _alarmGroupRepository.Find(id);
			if (alarmGroup == null)
			{
				throw new Exception($"AlarmGroup Where Id={id} NotFound");
			}
			groups.Add(alarmGroup);
			break;
		}
		default:
			throw new NotSupportedException($"AlarmFolderTreeDTO.Type = {type}");
		}
	}

	[HttpPut]
	[ProducesResponseType(typeof(List<AlarmFolderTreeDTO>), 200)]
	public async Task<IActionResult> DragAndMove(DragAndMoveRequest<AlarmFolderTreeDTO> request)
	{
		List<AlarmFolderTreeDTO> affected = new List<AlarmFolderTreeDTO>();
		DragAndMove(request.DragItem, request.DestinationHigherSort, ref affected);
		IEnumerable<AlarmFolder> enumerable = from p in affected
			where p.NodeType == AlarmFolderTreeType.Folder
			select CastToAlarmFolder(p);
		IEnumerable<AlarmGroup> gorup = from p in affected
			where p.NodeType == AlarmFolderTreeType.Group
			select CastToAlarmGroup(p);
		if (enumerable.Any())
		{
			await _alarmFolderRepository.UpdateRangeAsync(enumerable);
		}
		if (gorup.Any())
		{
			await _alarmGroupRepository.UpdateRangeAsync(gorup);
		}
		return Ok(affected);
	}

	private void DragAndMove(AlarmFolderTreeDTO currentDTO, int destinationHigherSort, ref List<AlarmFolderTreeDTO> affected)
	{
		switch (currentDTO.NodeType)
		{
		case AlarmFolderTreeType.Folder:
			DragAndMoveFolder(currentDTO, destinationHigherSort, ref affected);
			break;
		case AlarmFolderTreeType.Group:
			DragAndMoveGroup(currentDTO, destinationHigherSort, ref affected);
			break;
		}
	}

	private void DragAndMoveGroup(AlarmFolderTreeDTO currentDTO, int destinationHigherSort, ref List<AlarmFolderTreeDTO> affected)
	{
		AlarmGroup current = _alarmGroupRepository.AsQueryable().FirstOrDefault((AlarmGroup p) => p.Id == currentDTO.Id);
		if (current == null)
		{
			throw new KeyNotFoundException($"AlarmTypeGroup Where Id={currentDTO.Id} NotFound");
		}
		current.FolderID = currentDTO.ParentId;
		AlarmGroup alarmGroup = ((destinationHigherSort != -1) ? (from p in _alarmGroupRepository.AsQueryable()
			where p.FolderID == current.FolderID
			orderby p.Sort
			select p).FirstOrDefault((AlarmGroup p) => p.Sort > destinationHigherSort) : (from p in _alarmGroupRepository.AsQueryable()
			where p.FolderID == current.FolderID
			orderby p.Sort
			select p).FirstOrDefault());
		int num = destinationHigherSort + 1;
		if (!affected.Any((AlarmFolderTreeDTO p) => p.Id == current.Id))
		{
			current.Sort = num;
			affected.Add(Cast(current));
		}
		if (alarmGroup != null && alarmGroup.Sort == num)
		{
			DragAndMove(Cast(alarmGroup), num, ref affected);
		}
	}

	private void DragAndMoveFolder(AlarmFolderTreeDTO currentDTO, int destinationHigherSort, ref List<AlarmFolderTreeDTO> affected)
	{
		AlarmFolder current = _alarmFolderRepository.AsQueryable().FirstOrDefault((AlarmFolder p) => p.Id == currentDTO.Id);
		if (current == null)
		{
			throw new KeyNotFoundException($"AlarmTypeGroup Where Id={currentDTO.Id} NotFound");
		}
		current.ParentId = currentDTO.ParentId;
		AlarmFolder alarmFolder = ((destinationHigherSort != -1) ? (from p in _alarmFolderRepository.AsQueryable()
			where p.ParentId == current.ParentId
			orderby p.Sort
			select p).FirstOrDefault((AlarmFolder p) => p.Sort > destinationHigherSort) : (from p in _alarmFolderRepository.AsQueryable()
			where p.ParentId == current.ParentId
			orderby p.Sort
			select p).FirstOrDefault());
		int num = destinationHigherSort + 1;
		if (!affected.Any((AlarmFolderTreeDTO p) => p.Id == current.Id))
		{
			current.Sort = num;
			affected.Add(Cast(current));
		}
		if (alarmFolder != null && alarmFolder.Sort == num)
		{
			DragAndMove(Cast(alarmFolder), num, ref affected);
		}
	}

	private AlarmFolderTreeDTO Cast(AlarmFolder input)
	{
		return new AlarmFolderTreeDTO
		{
			Id = input.Id,
			ParentId = input.ParentId,
			Name = input.Name,
			NodeType = AlarmFolderTreeType.Folder,
			Sort = input.Sort
		};
	}

	private AlarmFolderTreeDTO Cast(AlarmGroup input)
	{
		return new AlarmFolderTreeDTO
		{
			Id = input.Id,
			ParentId = input.FolderID,
			Name = input.Name,
			NodeType = AlarmFolderTreeType.Group,
			Sort = input.Sort
		};
	}

	private AlarmFolder CastToAlarmFolder(AlarmFolderTreeDTO input)
	{
		return new AlarmFolder
		{
			Id = input.Id,
			ParentId = input.ParentId,
			Name = input.Name,
			Sort = input.Sort
		};
	}

	private AlarmGroup CastToAlarmGroup(AlarmFolderTreeDTO input)
	{
		return new AlarmGroup
		{
			Id = input.Id,
			FolderID = input.ParentId,
			Name = input.Name,
			Sort = input.Sort
		};
	}

	private async Task GeneFolderTreeAsync(AlarmFolderTreeDTO node)
	{
		List<AlarmFolderTreeDTO> children = new List<AlarmFolderTreeDTO>();
		List<AlarmFolder> folderChildren = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmFolderRepository.AsQueryable()
			orderby p.Sort
			where p.ParentId == node.Id
			select p);
		List<AlarmGroup> list = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmGroupRepository.AsQueryable()
			orderby p.Sort
			where p.FolderID == node.Id
			select p);
		folderChildren.ForEach((AlarmFolder item) =>
		{
			children.Add(Cast(item));
		});
		list.ForEach((AlarmGroup item) =>
		{
			children.Add(Cast(item));
		});
		foreach (AlarmFolderTreeDTO item in children.Where((AlarmFolderTreeDTO p) => p.NodeType == AlarmFolderTreeType.Folder))
		{
			await GeneFolderTreeAsync(item);
		}
		node.Children = children;
	}

	private async Task<int> GetMaxSortAsync(Guid? parentId)
	{
		int folderMax = 0;
		List<AlarmFolder> source = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmFolderRepository.AsQueryable()
			where p.ParentId == parentId
			select p);
		if (source.Any())
		{
			folderMax = source.Max((AlarmFolder p) => p.Sort);
		}
		int groupMax = 0;
		List<AlarmGroup> source2 = await EntityFrameworkQueryableExtensions.ToListAsync(from p in _alarmGroupRepository.AsQueryable()
			where p.FolderID == parentId
			select p);
		if (source2.Any())
		{
			groupMax = source2.Max((AlarmGroup p) => p.Sort);
		}
		return (folderMax > groupMax) ? folderMax : groupMax;
	}
}
