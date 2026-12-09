using CMS.Framework.Repository;
using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Repository.Abstractions;

public interface IScriptsResourceRepository : ITimeRepository<ScriptsResource>, IRepository<ScriptsResource>
{
}
