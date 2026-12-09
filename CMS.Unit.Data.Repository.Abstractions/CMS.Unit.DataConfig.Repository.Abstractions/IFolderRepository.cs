using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.DataConfig.Models;

namespace CMS.Unit.DataConfig.Repository.Abstractions;

public interface IFolderRepository : IRepository<Folder>
{
	Task<List<Folder>> FindChildrenAsync(Guid parentId);

	Task<List<Folder>> GetFoldersFuzzyAsync(string folderName);
}
