using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.View.Repository;

public class ViewNodeRepository<TDbContext> : TimeRepositoryBase<ViewNode>, IViewNodeRepository, ITimeRepository<ViewNode>, IRepository<ViewNode> where TDbContext : DbContext
{
	public ViewNodeRepository(TDbContext dbContext)
		: base((DbContext)dbContext)
	{
	}

	public List<string> GetStartWithNames(string name)
	{
		return (from x in DbContext.Set<ViewNode>()
			where EF.Functions.Like(x.Name, $"%{name}%")
			select x.Name).ToList();
	}

	public bool HasNode(string name)
	{
		return DbContext.Set<ViewNode>().Any((ViewNode x) => x.Name == name);
	}
}
