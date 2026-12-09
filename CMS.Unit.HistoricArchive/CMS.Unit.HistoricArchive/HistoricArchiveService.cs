using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.HistoricArchive.Abstractions;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.HistoricArchive.Models.Enums;
using CMS.Unit.HistoricArchive.Repository.Abstractions;
using CMS.Unit.HistoricArchive.Services;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.HistoricArchive;

public class HistoricArchiveService : IHistoricArchiveService
{
	private readonly IHistoricFolderRepository _historicFolderRepository;

	private readonly IHistoricGroupRepository _historicGroupRepository;

	private readonly IVarArchiveMappingRepository _varArchiveMappingRepository;

	private readonly IVariableQueryService _queryVariableService;

	private readonly HistoryDataService _historyDataService;

	public HistoricArchiveService(IHistoricFolderRepository historicFolderRepository, IHistoricGroupRepository historicGroupRepository, IVarArchiveMappingRepository varArchiveMappingRepository, IVariableQueryService queryVariableService, HistoryDataService historyDataService)
	{
		_historicFolderRepository = historicFolderRepository;
		_historicGroupRepository = historicGroupRepository;
		_varArchiveMappingRepository = varArchiveMappingRepository;
		_queryVariableService = queryVariableService;
		_historyDataService = historyDataService;
	}

	public Task<bool> FolderAnyAsync(Expression<Func<HistoricFolder, bool>> predicate)
	{
		return _historicFolderRepository.AnyAsync(predicate);
	}

	public async Task<IEnumerable<HistoricFolder>> GetFoldersAsync()
	{
		return (await _historicFolderRepository.GetAllAsync()).OrderBy((HistoricFolder o) => o.Sort);
	}

	public Task<HistoricFolder> AddFolderAsync(string name)
	{
		int maxSort = GetMaxSort(Guid.Empty);
		return _historicFolderRepository.AddAsync(new HistoricFolder
		{
			Id = Guid.NewGuid(),
			Name = name,
			CreateDateTime = DateTime.Now,
			Sort = maxSort + 1
		});
	}

	public async Task<HistoricFolder> RenameFolderAsync(Guid folderId, string name)
	{
		HistoricFolder historicFolder = await GetAndValidateFolderAsync(folderId);
		historicFolder.Name = name;
		return await _historicFolderRepository.UpdateAsync(historicFolder);
	}

	public async Task DeleteFolderAsync(Guid folderId)
	{
		HistoricFolder folder = await _historicFolderRepository.FindAsync(folderId);
		if (folder != null)
		{
			List<HistoricGroup> groups = await (from o in _historicGroupRepository.AsQueryable()
				where o.FolderId == folder.Id
				select o).ToListAsync();
			Guid[] groupIds = groups.Select((HistoricGroup o) => o.Id).ToArray();
			IQueryable<VarArchiveMapping> queryable = from o in _varArchiveMappingRepository.AsQueryable()
				where Enumerable.Contains(groupIds, o.HistoricGroupId)
				select o;
			if (queryable.Any())
			{
				ResetVarArchiveMapping(queryable);
				await _varArchiveMappingRepository.UpdateRangeAsync(queryable);
			}
			if (groups.Any())
			{
				await _historicGroupRepository.DeleteRangeAsync(groups);
			}
			await _historicFolderRepository.DeleteAsync(folder);
		}
	}

	public async Task SortFolderAsync(Guid folderId, int sort)
	{
		HistoricFolder historicFolder = await GetAndValidateFolderAsync(folderId);
		historicFolder.Sort = sort;
		List<HistoricFolder> list = (from o in _historicFolderRepository.AsQueryable()
			where o.Sort >= sort && o.Id != folderId
			select o).ToList();
		list.ForEach((HistoricFolder f) =>
		{
			f.Sort++;
		});
		await _historicFolderRepository.UpdateRangeAsync(list.Append(historicFolder));
		List<HistoricGroup> list2 = (from o in _historicGroupRepository.AsQueryable()
			where o.FolderId == Guid.Empty && o.Sort >= sort
			select o).ToList();
		list2.ForEach((HistoricGroup g) =>
		{
			g.Sort++;
		});
		await _historicGroupRepository.UpdateRangeAsync(list2);
	}

	public Task<bool> GroupAnyAsync(Expression<Func<HistoricGroup, bool>> predicate)
	{
		return _historicGroupRepository.AnyAsync(predicate);
	}

	public async Task<IEnumerable<HistoricGroup>> GetGroupsAsync()
	{
		return (await _historicGroupRepository.GetAllAsync()).OrderBy((HistoricGroup o) => o.Sort);
	}

	public Task<HistoricGroup> AddGroupAsync(Guid folderId, string name)
	{
		int maxSort = GetMaxSort(folderId);
		return _historicGroupRepository.AddAsync(new HistoricGroup
		{
			Id = Guid.NewGuid(),
			FolderId = folderId,
			Name = name,
			CreateDateTime = DateTime.Now,
			Sort = maxSort + 1
		});
	}

	public async Task<HistoricGroup> RenameGroupAsync(Guid groupId, string name)
	{
		HistoricGroup historicGroup = await GetAndValidateGroupAsync(groupId);
		historicGroup.Name = name;
		return await _historicGroupRepository.UpdateAsync(historicGroup);
	}

	public async Task DeleteGroupAsync(Guid groupId)
	{
		IQueryable<VarArchiveMapping> queryable = from o in _varArchiveMappingRepository.AsQueryable()
			where o.HistoricGroupId == groupId
			select o;
		if (queryable.Any())
		{
			ResetVarArchiveMapping(queryable);
			await _varArchiveMappingRepository.UpdateRangeAsync(queryable);
		}
		HistoricGroup historicGroup = await _historicGroupRepository.FindAsync(groupId);
		if (historicGroup != null)
		{
			await _historicGroupRepository.DeleteAsync(historicGroup);
		}
	}

	public async Task BackupGroupAsync(TextWriter textWriter, Guid groupId)
	{
		IEnumerable<VarTag> source = await GetMappingVarsAsync(groupId);
		await _historyDataService.BackupDataAsync(textWriter, source.Select((VarTag o) => o.Id.ToString()));
	}

	public async Task CleanupGroupAsync(Guid groupId)
	{
		IEnumerable<VarTag> source = await GetMappingVarsAsync(groupId);
		await _historyDataService.DeleteDataAsync(source.Select((VarTag o) => o.Id.ToString()));
	}

	public async Task<ArchiveSetting?> GetArchiveSettingAsync(Guid groupId)
	{
		return (await GetAndValidateGroupAsync(groupId)).ArchiveSetting;
	}

	public async Task<HistoricGroup> SetArchiveSettingAsync(Guid groupId, ArchiveSetting archiveSetting)
	{
		HistoricGroup historicGroup = await GetAndValidateGroupAsync(groupId);
		historicGroup.ArchiveSetting = archiveSetting;
		return await _historicGroupRepository.UpdateAsync(historicGroup);
	}

	public async Task<StorageSetting?> GetStorageSettingAsync(Guid groupId)
	{
		return (await GetAndValidateGroupAsync(groupId)).StorageSetting;
	}

	public async Task<HistoricGroup> SetStorageSettingAsync(Guid groupId, StorageSetting storageSetting)
	{
		HistoricGroup historicGroup = await GetAndValidateGroupAsync(groupId);
		historicGroup.StorageSetting = storageSetting;
		return await _historicGroupRepository.UpdateAsync(historicGroup);
	}

	public async Task SortGroupAsync(Guid groupId, int sort, Guid folderId)
	{
		HistoricGroup historicGroup = await GetAndValidateGroupAsync(groupId);
		historicGroup.Sort = sort;
		historicGroup.FolderId = folderId;
		List<HistoricGroup> list = (from o in _historicGroupRepository.AsQueryable()
			where o.FolderId == folderId && o.Sort >= sort && o.Id != groupId
			select o).ToList();
		list.ForEach((HistoricGroup g) =>
		{
			g.Sort++;
		});
		await _historicGroupRepository.UpdateRangeAsync(list.Append(historicGroup));
		if (folderId == Guid.Empty)
		{
			List<HistoricFolder> list2 = (from o in _historicFolderRepository.AsQueryable()
				where o.Sort >= sort
				select o).ToList();
			list2.ForEach((HistoricFolder f) =>
			{
				f.Sort++;
			});
			await _historicFolderRepository.UpdateRangeAsync(list2);
		}
	}

	public async Task<IEnumerable<VarTag>> GetMappingVarsAsync(Guid groupId)
	{
		List<VarTag> results = new List<VarTag>();
		IQueryable<VarArchiveMapping> query = from o in _varArchiveMappingRepository.AsQueryable()
			where o.HistoricGroupId == groupId
			select o;
		query = ((!(groupId == Guid.Empty)) ? query.Where((VarArchiveMapping o) => o.MapToHistoricGroup) : query.Where((VarArchiveMapping o) => !o.MapToHistoricGroup));
		VarTag[] tags = await _queryVariableService.FindTagListAsync();
		foreach (VarArchiveMapping mapping in await query.ToListAsync())
		{
			if (!(groupId == Guid.Empty) || (mapping.ArchiveSetting?.EnableArchive ?? false))
			{
				VarTag varTag = tags.FirstOrDefault((VarTag o) => o.Id == mapping.VarId);
				if (varTag != null)
				{
					results.Add(varTag);
				}
			}
		}
		return results;
	}

	public async Task<Dictionary<long, HistoricGroup>> GetMappingGroupsAsync(IEnumerable<long> varIds)
	{
		long[] arrVarIds = varIds.Distinct().ToArray();
		List<VarArchiveMapping> mappings = await (from o in _varArchiveMappingRepository.AsQueryable()
			where Enumerable.Contains(arrVarIds, o.VarId) && o.MapToHistoricGroup == true
			select o).ToListAsync();
		Guid[] arrGroupIds = mappings.Select((VarArchiveMapping o) => o.HistoricGroupId).Distinct().ToArray();
		List<HistoricGroup> source = await (from o in _historicGroupRepository.AsQueryable()
			where Enumerable.Contains(arrGroupIds, o.Id)
			select o).ToListAsync();
		Dictionary<long, HistoricGroup> dictionary = new Dictionary<long, HistoricGroup>();
		foreach (VarArchiveMapping mapping in mappings)
		{
			HistoricGroup historicGroup = source.FirstOrDefault((HistoricGroup o) => o.Id == mapping.HistoricGroupId);
			if (historicGroup != null)
			{
				dictionary[mapping.VarId] = historicGroup;
			}
		}
		return dictionary;
	}

	public async Task<Dictionary<long, ArchiveSetting?>> GetArchiveSettingAsync(IEnumerable<long> varIds)
	{
		return (await GetArchiveSettingExpandAsync(varIds)).ToDictionary((KeyValuePair<long, (Guid, string, ArchiveSetting, string)?> k) => k.Key, (KeyValuePair<long, (Guid, string, ArchiveSetting, string)?> v) => v.Value?.Item3);
	}

	public async Task<Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?>> GetArchiveSettingExpandAsync(IEnumerable<long> varIds)
	{
		Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?> result = new Dictionary<long, (Guid, string, ArchiveSetting, string)?>();
		long[] arrVarIds = varIds.Distinct().ToArray();
		if (arrVarIds.Length == 0)
		{
			return result;
		}
		List<VarArchiveMapping> source = await (from o in _varArchiveMappingRepository.AsQueryable()
			where Enumerable.Contains(arrVarIds, o.VarId)
			select o).ToListAsync();
		Dictionary<long, VarArchiveMapping> mappingDictionary = (from o in source
			group o by o.VarId).ToDictionary((IGrouping<long, VarArchiveMapping> o) => o.Key, (IGrouping<long, VarArchiveMapping> o) => o.First());
		Guid[] groupIds = (from o in source
			where o.MapToHistoricGroup
			select o.HistoricGroupId).Distinct().ToArray();
		List<HistoricGroup> source2 = ((groupIds.Length != 0) ? (await (from o in _historicGroupRepository.AsQueryable()
			where Enumerable.Contains(groupIds, o.Id)
			select o).ToListAsync()) : new List<HistoricGroup>());
		Dictionary<Guid, HistoricGroup> dictionary = source2.ToDictionary((HistoricGroup o) => o.Id, (HistoricGroup o) => o);
		long[] array = arrVarIds;
		foreach (long key in array)
		{
			if (mappingDictionary.TryGetValue(key, out var value))
			{
				if (value.MapToHistoricGroup)
				{
					if (!dictionary.TryGetValue(value.HistoricGroupId, out var value2))
					{
						result[key] = null;
					}
					else
					{
						result[key] = (value.HistoricGroupId, value2.Name, value2.ArchiveSetting, value2.Name);
					}
				}
				else
				{
					result[key] = (Guid.Empty, "默认组", value.ArchiveSetting, GetBriefMsg(value.ArchiveSetting));
				}
			}
			else
			{
				result[key] = null;
			}
		}
		return result;
	}

	public async Task SetMappingVarsAsync(Dictionary<long, ArchiveSetting> dicSettings)
	{
		if (!dicSettings.Any())
		{
			return;
		}
		IEnumerable<VarArchiveMapping> enumerable = await _varArchiveMappingRepository.GetVarArchiveMappingsAsync(dicSettings.Keys.ToArray());
		List<VarArchiveMapping> addMappings = new List<VarArchiveMapping>();
		foreach (long varId in dicSettings.Keys)
		{
			VarArchiveMapping varArchiveMapping = enumerable.FirstOrDefault((VarArchiveMapping o) => o.VarId == varId);
			if (varArchiveMapping != null)
			{
				varArchiveMapping.MapToHistoricGroup = false;
				varArchiveMapping.HistoricGroupId = Guid.Empty;
				varArchiveMapping.ArchiveSetting = dicSettings[varId];
			}
			else
			{
				addMappings.Add(new VarArchiveMapping
				{
					VarId = varId,
					MapToHistoricGroup = false,
					HistoricGroupId = Guid.Empty,
					ArchiveSetting = dicSettings[varId]
				});
			}
		}
		if (enumerable.Any())
		{
			await _varArchiveMappingRepository.UpdateRangeAsync(enumerable);
		}
		if (addMappings.Any())
		{
			await _varArchiveMappingRepository.AddRangeAsync(addMappings);
		}
	}

	public async Task SetMappingVarsAsync(Dictionary<long, Guid> dicSettings)
	{
		if (!dicSettings.Any())
		{
			return;
		}
		IEnumerable<VarArchiveMapping> enumerable = await _varArchiveMappingRepository.GetVarArchiveMappingsAsync(dicSettings.Keys.ToArray());
		List<VarArchiveMapping> addMappings = new List<VarArchiveMapping>();
		foreach (long varId in dicSettings.Keys)
		{
			VarArchiveMapping varArchiveMapping = enumerable.FirstOrDefault((VarArchiveMapping o) => o.VarId == varId);
			if (varArchiveMapping != null)
			{
				varArchiveMapping.MapToHistoricGroup = true;
				varArchiveMapping.HistoricGroupId = dicSettings[varId];
				continue;
			}
			addMappings.Add(new VarArchiveMapping
			{
				VarId = varId,
				MapToHistoricGroup = true,
				HistoricGroupId = dicSettings[varId]
			});
		}
		if (enumerable.Any())
		{
			await _varArchiveMappingRepository.UpdateRangeAsync(enumerable);
		}
		if (addMappings.Any())
		{
			await _varArchiveMappingRepository.AddRangeAsync(addMappings);
		}
	}

	public async Task SetMappingVarsAsync(long[] varIds, Guid groupId)
	{
		if (groupId == Guid.Empty)
		{
			await ResetMappingVarsAsync(varIds);
			return;
		}
		if (await _historicGroupRepository.FindAsync(groupId) == null)
		{
			throw new Exception("历史组不存在, 请刷新重试");
		}
		List<VarArchiveMapping> updateMappings = await (from o in _varArchiveMappingRepository.AsQueryable()
			where Enumerable.Contains(varIds, o.VarId)
			select o).ToListAsync();
		foreach (VarArchiveMapping item in updateMappings)
		{
			item.MapToHistoricGroup = true;
			item.HistoricGroupId = groupId;
		}
		IEnumerable<VarArchiveMapping> addMappings = Enumerable.Empty<VarArchiveMapping>();
		IEnumerable<long> addVarIds = varIds.Where((long o) => !updateMappings.Select((VarArchiveMapping varArchiveMapping) => varArchiveMapping.VarId).Contains(o));
		if (addVarIds.Any())
		{
			VarTag[] source = await _queryVariableService.FindTagListAsync();
			foreach (long varId in addVarIds)
			{
				if (!source.Any((VarTag o) => o.Id == varId))
				{
					throw new Exception($"变量id:{varId}不存在, 请刷新重试");
				}
				addMappings = addMappings.Append(new VarArchiveMapping
				{
					VarId = varId,
					HistoricGroupId = groupId,
					MapToHistoricGroup = true
				});
			}
		}
		if (updateMappings.Any())
		{
			await _varArchiveMappingRepository.UpdateRangeAsync(updateMappings);
		}
		if (addMappings.Any())
		{
			await _varArchiveMappingRepository.AddRangeAsync(addMappings);
		}
	}

	public async Task ResetMappingVarsAsync(IEnumerable<long> varIds)
	{
		List<VarArchiveMapping> list = await (from o in _varArchiveMappingRepository.AsQueryable()
			where varIds.Contains(o.VarId)
			select o).ToListAsync();
		ResetVarArchiveMapping(list);
		await _varArchiveMappingRepository.UpdateRangeAsync(list);
	}

	public string GetBriefMsg(ArchiveSetting? archiveSetting)
	{
		if (archiveSetting == null || !archiveSetting.EnableArchive)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(archiveSetting.ArchiveType.ToString());
		switch (archiveSetting.ArchiveType)
		{
		case ArchiveType.定时记录:
			stringBuilder.Append(", ").Append(archiveSetting.IntervalValue).Append(archiveSetting.IntervalUnit.ToString());
			break;
		case ArchiveType.变化记录:
			if (archiveSetting.EnableDeadZone)
			{
				stringBuilder.Append(", ").Append(archiveSetting.DeadZoneThreshold.ToString("f2"));
			}
			if (archiveSetting.EnableMinInterval)
			{
				stringBuilder.Append(", ").Append(archiveSetting.MinIntervalValue).Append(archiveSetting.MinIntervalUnit.ToString());
			}
			if (archiveSetting.EnableMaxInterval)
			{
				stringBuilder.Append(", ").Append(archiveSetting.MaxIntervalValue).Append(archiveSetting.MaxIntervalUnit.ToString());
			}
			break;
		}
		return stringBuilder.ToString();
	}

	public async Task MigrateSortsAsync()
	{
		List<HistoricFolder> folders = await (from o in _historicFolderRepository.AsQueryable()
			orderby o.CreateDateTime
			select o).ToListAsync();
		List<HistoricGroup> groups = await (from o in _historicGroupRepository.AsQueryable()
			orderby o.CreateDateTime
			select o).ToListAsync();
		if ((folders.Count == 0 && groups.Count == 0) || folders.Any((HistoricFolder o) => o.Sort > 0) || groups.Any((HistoricGroup o) => o.Sort > 0))
		{
			return;
		}
		int topSort = 1;
		folders.ForEach((HistoricFolder o) =>
		{
			o.Sort = topSort++;
		});
		await _historicFolderRepository.UpdateRangeAsync(folders);
		foreach (IGrouping<Guid, HistoricGroup> item in from o in groups
			group o by o.FolderId)
		{
			Guid key = item.Key;
			List<HistoricGroup> list = item.OrderBy((HistoricGroup o) => o.CreateDateTime).ToList();
			if (key == Guid.Empty)
			{
				list.ForEach((HistoricGroup o) =>
				{
					o.Sort = topSort++;
				});
				continue;
			}
			int sort = 1;
			list.ForEach((HistoricGroup o) =>
			{
				o.Sort = sort++;
			});
		}
		await _historicGroupRepository.UpdateRangeAsync(groups);
	}

	private void ResetVarArchiveMapping(IEnumerable<VarArchiveMapping> varArchiveMappings)
	{
		foreach (VarArchiveMapping varArchiveMapping in varArchiveMappings)
		{
			varArchiveMapping.MapToHistoricGroup = false;
			varArchiveMapping.HistoricGroupId = Guid.Empty;
			if (varArchiveMapping.ArchiveSetting != null)
			{
				varArchiveMapping.ArchiveSetting.EnableArchive = false;
			}
		}
	}

	private int GetMaxSort(Guid folderId)
	{
		int valueOrDefault = (from o in _historicGroupRepository.AsQueryable()
			where o.FolderId == folderId
			select o).Max((Expression<Func<HistoricGroup, int?>>)((HistoricGroup o) => o.Sort)).GetValueOrDefault();
		if (folderId == Guid.Empty)
		{
			return Math.Max(_historicFolderRepository.AsQueryable().Max((Expression<Func<HistoricFolder, int?>>)((HistoricFolder o) => o.Sort)).GetValueOrDefault(), valueOrDefault);
		}
		return valueOrDefault;
	}

	private async Task<HistoricGroup> GetAndValidateGroupAsync(Guid groupId)
	{
		return (await _historicGroupRepository.FindAsync(groupId)) ?? throw new Exception("历史组不存在, 请刷新重试");
	}

	private async Task<HistoricFolder> GetAndValidateFolderAsync(Guid folderId)
	{
		return (await _historicFolderRepository.FindAsync(folderId)) ?? throw new Exception("文件夹不存在, 请刷新重试");
	}
}
