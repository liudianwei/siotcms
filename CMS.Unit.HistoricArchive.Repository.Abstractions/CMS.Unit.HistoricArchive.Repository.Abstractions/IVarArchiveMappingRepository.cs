using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.HistoricArchive.Models;

namespace CMS.Unit.HistoricArchive.Repository.Abstractions;

public interface IVarArchiveMappingRepository : IRepository<VarArchiveMapping>
{
	Task<IEnumerable<VarArchiveMapping>> GetVarArchiveMappingsAsync(long[] varIds);
}
