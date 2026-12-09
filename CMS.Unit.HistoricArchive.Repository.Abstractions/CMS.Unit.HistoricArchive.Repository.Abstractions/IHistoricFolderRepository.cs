using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.HistoricArchive.Models;

namespace CMS.Unit.HistoricArchive.Repository.Abstractions;

public interface IHistoricFolderRepository : IRepository<HistoricFolder>
{
	Task<bool> AnyAsync(Expression<Func<HistoricFolder, bool>> predicate);
}
