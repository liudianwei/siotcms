using System.Collections.Generic;
using CMS.Framework.Repository;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Repository.Abstractions;

public interface IViewNodeRepository : ITimeRepository<ViewNode>, IRepository<ViewNode>
{
	bool HasNode(string name);

	List<string> GetStartWithNames(string name);
}
