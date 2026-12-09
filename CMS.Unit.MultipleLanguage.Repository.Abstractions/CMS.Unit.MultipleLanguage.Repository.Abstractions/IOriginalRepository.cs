using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface IOriginalRepository : IRepository<Original>
{
	Task<List<Original>> GetOriginalsAsync(long[]? ids = null);

	Task<List<Original>> GetOriginalsAsync(string[] texts);
}
