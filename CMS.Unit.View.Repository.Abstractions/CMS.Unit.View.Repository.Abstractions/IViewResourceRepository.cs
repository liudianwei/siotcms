using CMS.Framework.Repository;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Repository.Abstractions;

public interface IViewResourceRepository : ITimeRepository<ViewResource>, IRepository<ViewResource>
{
	int SaveChanged();
}
