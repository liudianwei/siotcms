using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.HistoricArchive.Models;

namespace CMS.Unit.HistoricArchive.Repository.Abstractions;

public interface IHistoricGroupRepository : IRepository<HistoricGroup>
{
	Task<bool> AnyAsync(Expression<Func<HistoricGroup, bool>> predicate);
}
