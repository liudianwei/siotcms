using System.Threading.Tasks;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface ITranslationEngineService
{
	Task<TranslationEngine> GetEngineAsync(TranslationEngineType type);

	Task<TranslationEngine> UpdateEngineAsync(TranslationEngine engine);

	Task<string> TranslateAsync(TranslationEngineType type, string originalText, string toLanguage);

	Task TestEngineAsync(TranslationEngine engine);
}
