using System.Threading.Tasks;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface ITranslateService
{
	Task<string> TranslateAsync(string originalText, string toLanguage);
}
