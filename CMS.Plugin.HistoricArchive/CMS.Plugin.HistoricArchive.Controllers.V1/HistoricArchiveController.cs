using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Plugin.HistoricArchive.Models;
using CMS.Project.Abstractions;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.VariableTimingData;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.HistoricArchive.Controllers.V1;

/// <summary>
/// 历史库模块
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class HistoricArchiveController : ControllerBase
{
	private const string DEFAULT_GROUP_NAME = "默认组";

	private readonly IHistoricArchiveService _historicArchiveService;

	private readonly IProjectServiceRunner _runner;

	public HistoricArchiveController(IHistoricArchiveService historicArchiveService, IProjectServiceRunner runner)
	{
		_historicArchiveService = historicArchiveService;
		_runner = runner;
	}

	[HttpGet("getinsertinfo")]
	public IActionResult GetInfluxBagCount([FromServices] VariableTimingDataServiceBox @operator)
	{
		return Ok(new
		{
			ItemsCount = @operator.TimeSeriesOperator?.ItemsCount,
			LastWriteTime = @operator.TimeSeriesOperator?.LastWriteTime,
			WriteCount = @operator.TimeSeriesOperator?.WriteCount
		});
	}

	/// <summary>
	/// 获取历史组树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	[ProducesResponseType(typeof(List<HistoricArchiveNodeDTO>), 200)]
	public async Task<ActionResult<List<HistoricArchiveNodeDTO>>> GetTree()
	{
		IEnumerable<HistoricFolder> folders = await _historicArchiveService.GetFoldersAsync();
		IEnumerable<HistoricGroup> enumerable = await _historicArchiveService.GetGroupsAsync();
		List<HistoricArchiveNodeDTO> list = new List<HistoricArchiveNodeDTO>();
		foreach (HistoricFolder folder in folders)
		{
			IEnumerable<HistoricGroup> enumerable2 = enumerable.Where((HistoricGroup o) => o.FolderId == folder.Id);
			list.Add(new HistoricArchiveNodeDTO
			{
				Id = folder.Id,
				Name = folder.Name,
				Type = 1,
				CreateDateTime = folder.CreateDateTime,
				Sort = folder.Sort,
				Children = enumerable2.Select((HistoricGroup o) => new HistoricArchiveNodeDTO
				{
					Id = o.Id,
					Name = o.Name,
					Type = 2,
					CreateDateTime = o.CreateDateTime,
					Sort = o.Sort
				})
			});
			enumerable = enumerable.Except(enumerable2);
		}
		foreach (HistoricGroup item in enumerable)
		{
			list.Add(new HistoricArchiveNodeDTO
			{
				Id = item.Id,
				Name = item.Name,
				Type = 2,
				CreateDateTime = item.CreateDateTime,
				Sort = item.Sort
			});
		}
		list = list.OrderBy((HistoricArchiveNodeDTO o) => o.Sort).ToList();
		list.Insert(0, new HistoricArchiveNodeDTO
		{
			Id = Guid.Empty,
			Name = "默认组",
			Type = 2,
			CreateDateTime = DateTime.Now,
			Sort = 0
		});
		return Ok(list);
	}

	/// <summary>
	/// 获取归档配置简要信息
	/// </summary>
	/// <param name="archiveSettingDTO"></param>
	/// <returns></returns>
	[HttpPost("briefmsg")]
	[ProducesResponseType(typeof(string), 200)]
	[ProducesResponseType(400)]
	public ActionResult<string> GetBriefMsg([FromBody] ArchiveSettingDTO archiveSettingDTO)
	{
		(bool, string) tuple = archiveSettingDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		return Ok(_historicArchiveService.GetBriefMsg(archiveSettingDTO.ToEntity()));
	}

	/// <summary>
	/// 新增文件夹
	/// </summary>
	/// <param name="addFolderDTO"></param>
	/// <returns></returns>
	[HttpPost("folder")]
	[ProducesResponseType(typeof(HistoricFolder), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddFolder([FromBody] AddFolderDTO addFolderDTO)
	{
		if (await _historicArchiveService.FolderAnyAsync((HistoricFolder o) => o.Name == addFolderDTO.Name))
		{
			return BadRequest("文件夹名称已存在, 请重新输入");
		}
		return Ok(await _historicArchiveService.AddFolderAsync(addFolderDTO.Name));
	}

	/// <summary>
	/// 编辑文件夹
	/// </summary>
	/// <param name="folderId">文件夹id</param>
	/// <param name="editFolderDTO"></param>
	/// <returns></returns>
	[HttpPut("folder/{folderId}")]
	[ProducesResponseType(typeof(HistoricFolder), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> EditFolder([FromRoute] Guid folderId, [FromBody] EditFolderDTO editFolderDTO)
	{
		if (await _historicArchiveService.FolderAnyAsync((HistoricFolder o) => o.Id != folderId && o.Name == editFolderDTO.Name))
		{
			return BadRequest("文件夹名称已存在, 请重新输入");
		}
		return Ok(await _historicArchiveService.RenameFolderAsync(folderId, editFolderDTO.Name));
	}

	/// <summary>
	/// 删除文件夹
	/// </summary>
	/// <param name="folderId">文件夹id</param>
	/// <returns></returns>
	[HttpDelete("folder/{folderId}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteFolder([FromRoute] Guid folderId)
	{
		await _historicArchiveService.DeleteFolderAsync(folderId);
		return Ok();
	}

	/// <summary>
	/// 调整文件夹排序
	/// </summary>
	/// <param name="folderId">文件夹id</param>
	/// <param name="sort">新的排序号</param>
	/// <returns></returns>
	[HttpPut("folder/{folderId}/sort/{sort}")]
	public async Task<IActionResult> SortFolder([FromRoute] Guid folderId, [FromRoute] int sort)
	{
		await _historicArchiveService.SortFolderAsync(folderId, sort);
		return Ok();
	}

	/// <summary>
	/// 获取所有历史组
	/// </summary>
	/// <returns></returns>
	[HttpGet("group")]
	[ProducesResponseType(typeof(IEnumerable<GroupDTO>), 200)]
	[ProducesResponseType(400)]
	public async Task<ActionResult<IEnumerable<GroupDTO>>> GetGroup()
	{
		IEnumerable<HistoricGroup> source = Enumerable.Empty<HistoricGroup>();
		source = source.Append(new HistoricGroup
		{
			Id = Guid.Empty,
			Name = "默认组"
		});
		IEnumerable<HistoricGroup> first = source;
		source = first.Concat(await _historicArchiveService.GetGroupsAsync());
		return Ok(source.Select((HistoricGroup o) => new GroupDTO
		{
			Id = o.Id,
			Name = o.Name
		}));
	}

	/// <summary>
	/// 新增历史组
	/// </summary>
	/// <param name="addGroupDTO"></param>
	/// <returns></returns>
	[HttpPost("group")]
	[ProducesResponseType(typeof(HistoricGroup), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddGroup([FromBody] AddGroupDTO addGroupDTO)
	{
		if (await _historicArchiveService.GroupAnyAsync((HistoricGroup o) => o.Name == addGroupDTO.Name))
		{
			return BadRequest("历史组名称已存在，请重新输入");
		}
		if (!addGroupDTO.FolderId.HasValue)
		{
			addGroupDTO.FolderId = Guid.Empty;
		}
		return Ok(await _historicArchiveService.AddGroupAsync(addGroupDTO.FolderId.Value, addGroupDTO.Name));
	}

	/// <summary>
	/// 编辑历史组
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="editGroupDTO"></param>
	/// <returns></returns>
	[HttpPut("group/{groupId}")]
	[ProducesResponseType(typeof(HistoricGroup), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> EditGroup([FromRoute] Guid groupId, [FromBody] EditGroupDTO editGroupDTO)
	{
		if (await _historicArchiveService.GroupAnyAsync((HistoricGroup o) => o.Id != groupId && o.Name == editGroupDTO.Name))
		{
			return BadRequest("历史组名称已存在, 请重新输入");
		}
		return Ok(await _historicArchiveService.RenameGroupAsync(groupId, editGroupDTO.Name));
	}

	/// <summary>
	/// 删除历史组
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <returns></returns>
	[HttpDelete("group/{groupId}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteGroup([FromRoute] Guid groupId)
	{
		await _historicArchiveService.DeleteGroupAsync(groupId);
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 调整历史组排序
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="sort">新的排序号</param>
	/// <param name="folderId"></param>
	/// <returns></returns>
	[HttpPut("group/{groupId}/sort/{sort}/folder/{folderId}")]
	public async Task<IActionResult> SortGroup([FromRoute] Guid groupId, [FromRoute] int sort, [FromRoute] Guid folderId)
	{
		await _historicArchiveService.SortGroupAsync(groupId, sort, folderId);
		return Ok();
	}

	/// <summary>
	/// 备份历史组
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <returns></returns>
	[HttpGet("group/{groupId}/backup")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> BackupGroup([FromRoute] Guid groupId)
	{
		MemoryStream stream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(stream, Encoding.GetEncoding("gb2312"));
		await _historicArchiveService.BackupGroupAsync(streamWriter, groupId);
		await streamWriter.FlushAsync();
		stream.Seek(0L, SeekOrigin.Begin);
		return new FileStreamResult(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
		{
			FileDownloadName = "Archive_Backup-" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv"
		};
	}

	/// <summary>
	/// 清除历史组
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <returns></returns>
	[HttpGet("group/{groupId}/cleanup")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> CleanupGroup([FromRoute] Guid groupId)
	{
		await _historicArchiveService.CleanupGroupAsync(groupId);
		return Ok();
	}

	/// <summary>
	/// 获取历史组变量
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="extra">额外字段</param>
	/// <returns></returns>
	[HttpGet("group/{groupId}/var/{extra?}")]
	[ProducesResponseType(typeof(IEnumerable<GroupVarsDTO>), 200)]
	public async Task<ActionResult<IEnumerable<GroupVarsDTO>>> GetGroupVars([FromRoute] Guid groupId, [FromRoute] bool? extra)
	{
		IEnumerable<VarTag> source = await _historicArchiveService.GetMappingVarsAsync(groupId);
		IEnumerable<GroupVarsDTO> enumerable = Enumerable.Empty<GroupVarsDTO>();
		if (extra.HasValue && extra.Value)
		{
			enumerable = enumerable.Append(new GroupVarsDTO
			{
				Id = -1L,
				Name = "记录时间",
				Description = string.Empty,
				Type = VariableDataTypeConverter.ToTypeString(VariableDataType.DateTime)
			});
		}
		enumerable = enumerable.Concat(source.Select((VarTag o) => new GroupVarsDTO
		{
			Id = o.Id,
			Name = o.Name,
			Description = o.Description,
			Type = (VariableDataTypeConverter.ToTypeString(o.DataType) ?? string.Empty)
		}));
		return Ok(enumerable);
	}

	/// <summary>
	/// 添加历史组变量
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="varIds">变量id</param>
	/// <returns></returns>
	[HttpPut("group/{groupId}/var")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddGroupVars([FromRoute] Guid groupId, [FromBody] IEnumerable<long> varIds)
	{
		await _historicArchiveService.SetMappingVarsAsync(varIds.ToArray(), groupId);
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 重置历史组变量
	/// </summary>
	/// <param name="varIds">变量id</param>
	/// <returns></returns>
	[HttpDelete("group/{groupId}/var")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> ResetGroupVars([FromBody] IEnumerable<long> varIds)
	{
		await _historicArchiveService.ResetMappingVarsAsync(varIds);
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 获取归档配置
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <returns></returns>
	[HttpGet("group/{groupId}/archivesetting")]
	[ProducesResponseType(typeof(ArchiveSettingDTO), 200)]
	public async Task<ActionResult<ArchiveSettingDTO>> GetArchiveSetting([FromRoute] Guid groupId)
	{
		return Ok(ArchiveSettingDTO.FromEntity(await _historicArchiveService.GetArchiveSettingAsync(groupId)));
	}

	/// <summary>
	/// 设置归档配置
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="archiveSettingDTO"></param>
	/// <returns></returns>
	[HttpPut("group/{groupId}/archivesetting")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SetArchiveSetting([FromRoute] Guid groupId, [FromBody] ArchiveSettingDTO archiveSettingDTO)
	{
		(bool, string) tuple = archiveSettingDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		await _historicArchiveService.SetArchiveSettingAsync(groupId, archiveSettingDTO.ToEntity());
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 获取存储设置
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <returns></returns>
	[HttpGet("group/{groupId}/storagesetting")]
	[ProducesResponseType(typeof(StorageSettingDTO), 200)]
	public async Task<ActionResult<StorageSettingDTO>> GetStorageSetting([FromRoute] Guid groupId)
	{
		return Ok(StorageSettingDTO.FromEntity(await _historicArchiveService.GetStorageSettingAsync(groupId)));
	}

	/// <summary>
	/// 设置存储设置
	/// </summary>
	/// <param name="groupId">历史组id</param>
	/// <param name="storageSettingDTO"></param>
	/// <returns></returns>
	[HttpPut("group/{groupId}/storagesetting")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SetStorageSetting([FromRoute] Guid groupId, [FromBody] StorageSettingDTO storageSettingDTO)
	{
		(bool, string) tuple = storageSettingDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		await _historicArchiveService.SetStorageSettingAsync(groupId, storageSettingDTO.ToEntity());
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 设置变量历史归档配置
	/// </summary>
	/// <param name="setVarArchiveDTOs"></param>
	/// <returns></returns>
	[HttpPut("var/archivesetting")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SetVarArchive([FromBody] IEnumerable<SetVarArchiveDTO> setVarArchiveDTOs)
	{
		Dictionary<long, ArchiveSetting> dictionary = new Dictionary<long, ArchiveSetting>();
		Dictionary<long, Guid> dicGroupSettings = new Dictionary<long, Guid>();
		foreach (SetVarArchiveDTO setVarArchiveDTO in setVarArchiveDTOs)
		{
			if (setVarArchiveDTO.GroupId == Guid.Empty)
			{
				(bool, string) tuple = setVarArchiveDTO.Check();
				if (!tuple.Item1)
				{
					return BadRequest(tuple.Item2);
				}
				dictionary[setVarArchiveDTO.VarId] = setVarArchiveDTO.ToEntity();
			}
			else
			{
				dicGroupSettings[setVarArchiveDTO.VarId] = setVarArchiveDTO.GroupId;
			}
		}
		await _historicArchiveService.SetMappingVarsAsync(dictionary);
		await _historicArchiveService.SetMappingVarsAsync(dicGroupSettings);
		await _runner.ReloadDataPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 变量是否已绑定历史组
	/// </summary>
	/// <param name="varIds">变量id</param>
	/// <returns></returns>
	[HttpPost("var/bindinggroup")]
	[ProducesResponseType(typeof(bool), 200)]
	public async Task<ActionResult<bool>> ExistsGroupVars([FromBody] IEnumerable<long> varIds)
	{
		return Ok((await _historicArchiveService.GetMappingGroupsAsync(varIds)).Any());
	}
}
