using System.Collections.Generic;
using CMS.Framework.Repository;
using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Repository.Abstractions;

public interface IScriptsNodeRepository : ITimeRepository<ScriptsNode>, IRepository<ScriptsNode>
{
	bool HasNode(string name);

	List<string> GetStartWithNames(string name);
}
