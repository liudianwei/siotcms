using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface ITranslationRepository : IRepository<Translation>
{
	Task<List<Translation>> GetTranslationsAsync(long[]? ids = null);

	Task<List<Translation>> GetTranslationsAsync(long[]? originalIds, long? languageListId = null);
}
