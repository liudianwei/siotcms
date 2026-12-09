using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IFolderService
{
	Task<IEnumerable<Folder>> GetFoldersAsync();

	Task<List<Folder>> GetFolderChildrenAsync(Guid id);

	Task<Folder?> CreateReplicasAsync(Guid folderId);

	Task Sort(NodeType nodeType, Guid id, int sort, Guid? parentId = null);

	Task<List<Guid>> DeleteFolderAsync(Guid id);

	Task<Folder?> RenameFolderAsync(Guid id, string name);

	Task<Folder> AddFolderAsync(Guid parentId, string name, int sort, Action<Folder>? settings = null);
}
