using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CMS.Unit.HistoricArchive.Models;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.HistoricArchive.Abstractions;

public interface IHistoricArchiveService
{
	Task<bool> FolderAnyAsync(Expression<Func<HistoricFolder, bool>> predicate);

	Task<IEnumerable<HistoricFolder>> GetFoldersAsync();

	Task<HistoricFolder> AddFolderAsync(string name);

	Task<HistoricFolder> RenameFolderAsync(Guid folderId, string name);

	Task DeleteFolderAsync(Guid folderId);

	Task SortFolderAsync(Guid folderId, int sort);

	Task<bool> GroupAnyAsync(Expression<Func<HistoricGroup, bool>> predicate);

	Task<IEnumerable<HistoricGroup>> GetGroupsAsync();

	Task<HistoricGroup> AddGroupAsync(Guid folderId, string name);

	Task<HistoricGroup> RenameGroupAsync(Guid groupId, string name);

	Task DeleteGroupAsync(Guid groupId);

	Task BackupGroupAsync(TextWriter textWriter, Guid groupId);

	Task CleanupGroupAsync(Guid groupId);

	Task<ArchiveSetting?> GetArchiveSettingAsync(Guid groupId);

	Task<HistoricGroup> SetArchiveSettingAsync(Guid groupId, ArchiveSetting archiveSetting);

	Task<StorageSetting?> GetStorageSettingAsync(Guid groupId);

	Task<HistoricGroup> SetStorageSettingAsync(Guid groupId, StorageSetting storageSetting);

	Task SortGroupAsync(Guid groupId, int sort, Guid folderId);

	Task<IEnumerable<VarTag>> GetMappingVarsAsync(Guid groupId);

	Task<Dictionary<long, HistoricGroup>> GetMappingGroupsAsync(IEnumerable<long> varIds);

	Task<Dictionary<long, ArchiveSetting?>> GetArchiveSettingAsync(IEnumerable<long> varIds);

	Task<Dictionary<long, (Guid, string?, ArchiveSetting?, string?)?>> GetArchiveSettingExpandAsync(IEnumerable<long> varIds);

	Task SetMappingVarsAsync(Dictionary<long, ArchiveSetting> dicSettings);

	Task SetMappingVarsAsync(Dictionary<long, Guid> dicSettings);

	Task SetMappingVarsAsync(long[] varIds, Guid groupId);

	Task ResetMappingVarsAsync(IEnumerable<long> varIds);

	string GetBriefMsg(ArchiveSetting? archiveSetting);

	Task MigrateSortsAsync();
}
