using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Repository.Abstractions;

public interface ITranslationEngineRepository : IRepository<TranslationEngine>
{
	Task<TranslationEngine?> GetByTypeAsync(TranslationEngineType type);
}
