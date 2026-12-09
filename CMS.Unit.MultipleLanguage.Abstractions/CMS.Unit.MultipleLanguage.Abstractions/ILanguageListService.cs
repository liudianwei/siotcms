using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface ILanguageListService
{
	Task InitializeLanguageListAsync();

	Task<LanguageList?> GetLanguageListAsync(long id);

	Task<LanguageList?> GetLanguageListAsync(string languageType);

	Task<IEnumerable<LanguageList>> GetLanguageListsAsync();

	Task<LanguageList> AddLanguageListAsync(string languageType, string name);

	Task<bool> SwitchLanguageListAsync(long id);

	Task EditLanguageListAsync(long id, string languageType, string name);

	Task DeleteLanguageListAsync(long id);
}
