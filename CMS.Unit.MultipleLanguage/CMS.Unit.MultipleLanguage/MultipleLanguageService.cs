using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Repository;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;

namespace CMS.Unit.MultipleLanguage;

public class MultipleLanguageService : IMultipleLanguageService
{
	private static readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(1, 1);

	private readonly IOriginalRepository _originalRepository;

	private readonly ITranslationRepository _translationRepository;

	private readonly IMappingRepository _mappingRepository;

	private readonly ILanguageListRepository _languageListRepository;

	private readonly ILanguageService _langService;

	public MultipleLanguageService(IOriginalRepository originalRepository, ITranslationRepository translationRepository, IMappingRepository mappingRepository, ILanguageListRepository languageListRepository, ILanguageService langService)
	{
		_originalRepository = originalRepository;
		_translationRepository = translationRepository;
		_mappingRepository = mappingRepository;
		_languageListRepository = languageListRepository;
		_langService = langService;
	}

	public Dictionary<string, string> GetLanguageListLanguageTypes()
	{
		return _langService.SupportCultures.ToDictionary((CultureInfo k) => k.Name, (CultureInfo v) => v.DisplayName);
	}

	public Task<bool> EnsureMultipleLanguagesAsync(long languagelistid)
	{
		return Task.FromResult(_translationRepository.AsQueryable().Any((Translation x) => x.LanguageListId == languagelistid && !string.IsNullOrWhiteSpace(x.Text)));
	}

	public async Task<List<TextList>> GetMultipleLanguagesAsync(long languagelistid, TranslationStatus status, CreationStatus creationStatus, string? keyword)
	{
		List<TextList> multipleLanguages = new List<TextList>();
		IOrderedEnumerable<Original> originals = from o in await _originalRepository.AsQueryable().ToListAsync()
			orderby o.Automatic descending, o.CreateDateTime
			select o;
		long[] originalIds = originals.Select((Original o) => o.Id).ToArray();
		List<Translation> source = await (from o in _translationRepository.AsQueryable()
			where Enumerable.Contains(originalIds, o.OriginalId) && o.LanguageListId == languagelistid
			select o).ToListAsync();
		long num = 0L;
		foreach (Original original in originals)
		{
			if ((creationStatus != CreationStatus.自动创建 || original.Automatic) && (creationStatus != CreationStatus.手动创建 || !original.Automatic))
			{
				string text = source.FirstOrDefault((Translation o) => o.OriginalId == original.Id && o.LanguageListId == languagelistid)?.Text ?? string.Empty;
				if ((status != TranslationStatus.已翻译 || !string.IsNullOrWhiteSpace(text)) && (status != TranslationStatus.未翻译 || string.IsNullOrWhiteSpace(text)) && (string.IsNullOrWhiteSpace(keyword) || original.Text.Contains(keyword) || text.Contains(keyword)))
				{
					TextList textList = new TextList();
					num = (textList.No = num + 1);
					textList.Automatic = original.Automatic;
					textList.OriginalId = original.Id;
					textList.OriginalText = original.Text;
					textList.TranslationText = text;
					multipleLanguages.Add(textList);
				}
			}
		}
		return multipleLanguages;
	}

	public async Task<List<ViewText>> GetMultipleLanguagesAsync(string languageType, bool? enable)
	{
		return await GetMultipleLanguagesAsync(languageType, enable, await _mappingRepository.GetMappingsAsync());
	}

	public async Task<List<ViewText>> GetMultipleLanguagesAsync(MappingType mappingType, string languageType, bool? enable)
	{
		return await GetMultipleLanguagesAsync(languageType, enable, await _mappingRepository.GetMappingsAsync(mappingType));
	}

	private async Task<List<ViewText>> GetMultipleLanguagesAsync(string languageType, bool? enable, List<Mapping> mapping)
	{
		List<ViewText> multipleLanguages = new List<ViewText>();
		long[] originalIds = mapping.Select((Mapping o) => o.OriginalId).Distinct().ToArray();
		List<Original> originals = await _originalRepository.GetOriginalsAsync(originalIds);
		IEnumerable<Original> enumerable = await _originalRepository.SearchAsync((Original x) => !x.Automatic);
		originalIds = originalIds.Concat(enumerable.Select((Original x) => x.Id)).ToArray();
		originals = originals.Concat(enumerable).ToList();
		LanguageList languageList = null;
		if (enable.HasValue)
		{
			languageList = await _languageListRepository.GetLanguageListAsync(languageType, enable.Value);
		}
		else
		{
			languageList = await _languageListRepository.GetLanguageListAsync(languageType);
		}
		if (languageList == null || originalIds == null || !originals.Any())
		{
			return multipleLanguages;
		}
		List<Translation> translations = await _translationRepository.GetTranslationsAsync(originalIds, languageList.Id);
		originals.ForEach((Original item) =>
		{
			Translation translation = translations.FirstOrDefault((Translation o) => o.OriginalId == item.Id && o.LanguageListId == languageList.Id);
			multipleLanguages.Add(new ViewText
			{
				OriginalText = item.Text,
				TranslationText = (translation?.Text ?? string.Empty)
			});
		});
		return multipleLanguages;
	}

	public async Task<Dictionary<string, Dictionary<string, string>>> GetAllMultipleLanguagesAsync(long languageListId, TranslationStatus status, CreationStatus creationStatus, string? keyword, bool? enable = null)
	{
		List<LanguageList> languageLists = (await _languageListRepository.GetAllAsync()).OrderBy((LanguageList o) => o.LanguageType).ToList();
		if (enable.HasValue)
		{
			languageLists = languageLists.Where((LanguageList x) => x.Enable == enable.Value).ToList();
		}
		long[] languageListIds = languageLists.Select((LanguageList o) => o.Id).ToArray();
		List<Original> originals = (from o in await _originalRepository.AsQueryable().ToListAsync()
			orderby o.Automatic descending, o.CreateDateTime
			select o).ToList();
		long[] originalIds = originals.Select((Original o) => o.Id).ToArray();
		List<Translation> source = await (from o in _translationRepository.AsQueryable()
			where Enumerable.Contains(originalIds, o.OriginalId) && Enumerable.Contains(languageListIds, o.LanguageListId)
			select o).ToListAsync();
		for (int num = originals.Count - 1; num >= 0; num--)
		{
			Original original = originals[num];
			if ((creationStatus == CreationStatus.自动创建 && !original.Automatic) || (creationStatus == CreationStatus.手动创建 && original.Automatic))
			{
				originals.RemoveAt(num);
			}
			else
			{
				string text = source.FirstOrDefault((Translation o) => o.OriginalId == original.Id && o.LanguageListId == languageListId)?.Text ?? string.Empty;
				if ((status == TranslationStatus.已翻译 && string.IsNullOrWhiteSpace(text)) || (status == TranslationStatus.未翻译 && !string.IsNullOrWhiteSpace(text)) || (!string.IsNullOrWhiteSpace(keyword) && !original.Text.Contains(keyword) && !text.Contains(keyword)))
				{
					originals.RemoveAt(num);
				}
			}
		}
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		foreach (Original original2 in originals)
		{
			dictionary[original2.Text] = new Dictionary<string, string>();
			foreach (LanguageList languageList in languageLists)
			{
				Translation translation = source.FirstOrDefault((Translation o) => o.OriginalId == original2.Id && o.LanguageListId == languageList.Id);
				dictionary[original2.Text][languageList.Name] = translation?.Text ?? string.Empty;
			}
		}
		return dictionary;
	}

	public async Task InsertsOrUpdatesAsync(long languagelistid, List<TextList> textLists)
	{
		long[] originalIds = (from o in textLists
			where o.OriginalId > 0
			select o.OriginalId).ToArray();
		List<Original> updateOriginals = await _originalRepository.GetOriginalsAsync(originalIds);
		List<Translation> updateTranslations = await _translationRepository.GetTranslationsAsync(originalIds, languagelistid);
		List<Original> insertOriginals = new List<Original>();
		List<Translation> insertTranslations = new List<Translation>();
		List<Translation> insertTranslationsWithoutOriginalId = new List<Translation>();
		foreach (TextList textList in textLists)
		{
			Original updateOriginal = updateOriginals.FirstOrDefault((Original o) => o.Id == textList.OriginalId);
			if (updateOriginal != null)
			{
				updateOriginal.Text = textList.OriginalText;
				Translation translation = updateTranslations.FirstOrDefault((Translation o) => o.LanguageListId == languagelistid && o.OriginalId == updateOriginal.Id);
				if (translation != null)
				{
					translation.Text = textList.TranslationText;
					continue;
				}
				insertTranslations.Add(new Translation
				{
					LanguageListId = languagelistid,
					OriginalId = updateOriginal.Id,
					CreateDateTime = DateTime.Now,
					Text = textList.TranslationText
				});
			}
			else
			{
				insertOriginals.Add(new Original
				{
					Text = textList.OriginalText,
					Automatic = false,
					CreateDateTime = DateTime.Now
				});
				insertTranslationsWithoutOriginalId.Add(new Translation
				{
					OriginalId = insertOriginals.Count - 1,
					CreateDateTime = DateTime.Now,
					LanguageListId = languagelistid,
					Text = textList.TranslationText
				});
			}
		}
		await _originalRepository.UpdateRangeAsync(updateOriginals);
		await _translationRepository.UpdateRangeAsync(updateTranslations);
		if (insertTranslations.Any())
		{
			await _translationRepository.AddRangeAsync(insertTranslations);
		}
		if (insertOriginals.Any() && insertTranslationsWithoutOriginalId.Any())
		{
			await _originalRepository.AddRangeAsync(insertOriginals);
			insertTranslationsWithoutOriginalId.ForEach((Translation item) =>
			{
				item.OriginalId = insertOriginals[(int)item.OriginalId].Id;
			});
			await _translationRepository.AddRangeAsync(insertTranslationsWithoutOriginalId);
		}
	}

	public async Task DeletesAsync(long[] OriginalIds)
	{
		List<Original> originals = await _originalRepository.GetOriginalsAsync(OriginalIds);
		List<Translation> translations = await _translationRepository.GetTranslationsAsync(OriginalIds, null);
		List<Mapping> mappings = await _mappingRepository.GetMappingsByOriginalIdsAsync(OriginalIds, null);
		await _originalRepository.DeleteRangeAsync(originals);
		await _translationRepository.DeleteRangeAsync(translations);
		await _mappingRepository.DeleteRangeAsync(mappings);
	}

	public async Task ImportAsync(Dictionary<long, List<TextList>> dicLanguageListTextList)
	{
		IEnumerable<LanguageList> allLanguageList = await _languageListRepository.GetAllAsync();
		List<Original> allOriginals = await _originalRepository.GetOriginalsAsync();
		List<Translation> list = await _translationRepository.GetTranslationsAsync();
		List<Original> insertOriginals = new List<Original>();
		List<Translation> insertTranslations = new List<Translation>();
		List<Translation> insertTranslationsWithoutOriginalId = new List<Translation>();
		foreach (long languageListId in dicLanguageListTextList.Keys)
		{
			if (allLanguageList.FirstOrDefault((LanguageList o) => o.Id == languageListId) == null)
			{
				continue;
			}
			IEnumerable<string> source = from o in dicLanguageListTextList[languageListId]
				group o by o.OriginalText into o
				where o.Count() > 1
				select o.Key;
			if (source.Any())
			{
				throw new Exception("原始文本不能重复：" + string.Join(",", source.Distinct()));
			}
			foreach (TextList item in dicLanguageListTextList[languageListId])
			{
				Original original = allOriginals.FirstOrDefault((Original o) => item.OriginalText.Equals(o.Text));
				if (original != null)
				{
					Translation translation = list.FirstOrDefault((Translation o) => o.LanguageListId == languageListId && o.OriginalId == original.Id);
					if (translation != null)
					{
						translation.Text = item.TranslationText;
						continue;
					}
					insertTranslations.Add(new Translation
					{
						LanguageListId = languageListId,
						OriginalId = original.Id,
						Text = item.TranslationText,
						CreateDateTime = DateTime.Now
					});
					continue;
				}
				Original original2 = insertOriginals.FirstOrDefault((Original o) => item.OriginalText.Equals(o.Text));
				if (original2 != null)
				{
					insertTranslationsWithoutOriginalId.Add(new Translation
					{
						OriginalId = insertOriginals.IndexOf(original2),
						LanguageListId = languageListId,
						Text = item.TranslationText,
						CreateDateTime = DateTime.Now
					});
				}
				else
				{
					insertOriginals.Add(new Original
					{
						Text = item.OriginalText,
						Automatic = false,
						CreateDateTime = DateTime.Now
					});
					insertTranslationsWithoutOriginalId.Add(new Translation
					{
						OriginalId = insertOriginals.Count - 1,
						LanguageListId = languageListId,
						Text = item.TranslationText,
						CreateDateTime = DateTime.Now
					});
				}
			}
		}
		await _translationRepository.UpdateRangeAsync(list);
		if (insertTranslations.Any())
		{
			await _translationRepository.AddRangeAsync(insertTranslations);
		}
		if (insertOriginals.Any() && insertTranslationsWithoutOriginalId.Any())
		{
			await _originalRepository.AddRangeAsync(insertOriginals);
			insertTranslationsWithoutOriginalId.ForEach((Translation translation2) =>
			{
				translation2.OriginalId = insertOriginals[(int)translation2.OriginalId].Id;
			});
			await _translationRepository.AddRangeAsync(insertTranslationsWithoutOriginalId);
		}
	}

	public async Task SyncAsync(MappingType mappingType, string attachmentId, string[]? originalTexts)
	{
		await _semaphoreSlim.WaitAsync();
		try
		{
			List<Mapping> allMappings = await _mappingRepository.GetMappingsAsync(mappingType);
			List<Original> source = await _originalRepository.GetOriginalsAsync();
			List<Mapping> mappings = allMappings.Where((Mapping o) => o.AttachmentId == attachmentId).ToList();
			List<Original> source2 = source.Where((Original o) => mappings.Select((Mapping mapping2) => mapping2.OriginalId).Contains(o.Id)).ToList();
			List<Original> insertOriginals = new List<Original>();
			List<Mapping> insertMappingsWithoutOriginalId = new List<Mapping>();
			List<Mapping> insertMappings = new List<Mapping>();
			List<Mapping> list = mappings.ToList();
			List<long> deleteMappingIds = list.Select((Mapping o) => o.Id).ToList();
			List<long> notDeleteMappingIds = (from o in allMappings
				where !deleteMappingIds.Contains(o.Id)
				select o.OriginalId).ToList();
			List<Original> deleteOriginals = source2.Where((Original o) => o.Automatic && !notDeleteMappingIds.Contains(o.Id)).ToList();
			if (originalTexts != null && originalTexts.Any())
			{
				foreach (string originalText in originalTexts)
				{
					if (string.IsNullOrWhiteSpace(originalText))
					{
						continue;
					}
					Original allOriginal = source.FirstOrDefault((Original o) => o.Text.Equals(originalText));
					if (allOriginal == null)
					{
						insertOriginals.Add(new Original
						{
							Automatic = true,
							CreateDateTime = DateTime.Now,
							Text = originalText
						});
						insertMappingsWithoutOriginalId.Add(new Mapping
						{
							OriginalId = insertOriginals.Count - 1,
							AttachmentId = attachmentId,
							MappingType = mappingType
						});
						continue;
					}
					deleteOriginals.Remove(allOriginal);
					Mapping mapping = mappings.FirstOrDefault((Mapping o) => o.OriginalId == allOriginal.Id);
					if (mapping != null)
					{
						list.Remove(mapping);
						continue;
					}
					insertMappings.Add(new Mapping
					{
						OriginalId = allOriginal.Id,
						AttachmentId = attachmentId,
						MappingType = mappingType
					});
				}
			}
			await _mappingRepository.DeleteRangeAsync(list);
			await _originalRepository.DeleteRangeAsync(deleteOriginals);
			if (insertMappings.Any())
			{
				await _mappingRepository.AddRangeAsync(insertMappings);
			}
			if (insertOriginals.Any() && insertMappingsWithoutOriginalId.Any())
			{
				await _originalRepository.AddRangeAsync(insertOriginals);
				insertMappingsWithoutOriginalId.ForEach((Mapping item) =>
				{
					item.OriginalId = insertOriginals[(int)item.OriginalId].Id;
				});
				await _mappingRepository.AddRangeAsync(insertMappingsWithoutOriginalId);
			}
		}
		finally
		{
			_semaphoreSlim.Release();
		}
	}
}
