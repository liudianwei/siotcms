using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Abstractions;

public interface IMultipleLanguageService
{
	Dictionary<string, string> GetLanguageListLanguageTypes();

	Task<bool> EnsureMultipleLanguagesAsync(long languagelistid);

	Task<List<TextList>> GetMultipleLanguagesAsync(long languagelistid, TranslationStatus status, CreationStatus creationStatus, string? keyword);

	Task<List<ViewText>> GetMultipleLanguagesAsync(string languageType, bool? enable);

	Task<List<ViewText>> GetMultipleLanguagesAsync(MappingType mappingType, string languageType, bool? enable);

	Task<Dictionary<string, Dictionary<string, string>>> GetAllMultipleLanguagesAsync(long languageListId, TranslationStatus status, CreationStatus creationStatus, string? keyword, bool? enable = null);

	Task InsertsOrUpdatesAsync(long languagelistid, List<TextList> textLists);

	Task DeletesAsync(long[] OriginalIds);

	Task ImportAsync(Dictionary<long, List<TextList>> dicLanguageListTextList);

	Task SyncAsync(MappingType mappingType, string attachmentId, string[]? originalTexts);
}
