using CMS.Explorer.Plugin.Project.Models;
using CMS.Framework.Repository;

namespace CMS.Explorer.Plugin.Project.Repositories;

public interface IProjectInfoRepository : ITimeRepository<ProjectInfo>, IRepository<ProjectInfo>
{
}
