using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.Scripts.Models.Entities;
using CMS.Unit.Scripts.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Scripts.Repository;

public class ScriptsNodeRepository<TDbContext> : TimeRepositoryBase<ScriptsNode>, IScriptsNodeRepository, ITimeRepository<ScriptsNode>, IRepository<ScriptsNode> where TDbContext : DbContext
{
	public ScriptsNodeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public List<string> GetStartWithNames(string name)
	{
		return (from x in DbContext.Set<ScriptsNode>()
			where EF.Functions.Like(x.Name, $"%{name}%")
			select x.Name).ToList();
	}

	public bool HasNode(string name)
	{
		return DbContext.Set<ScriptsNode>().Any((ScriptsNode x) => x.Name == name);
	}
}
