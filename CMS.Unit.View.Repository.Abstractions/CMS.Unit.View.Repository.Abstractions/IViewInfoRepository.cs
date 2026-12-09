using CMS.Framework.Repository;
using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Repository.Abstractions;

public interface IViewInfoRepository : ITimeRepository<ViewInfo>, IRepository<ViewInfo>
{
}
