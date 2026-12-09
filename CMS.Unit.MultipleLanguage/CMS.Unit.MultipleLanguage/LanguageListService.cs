using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;

namespace CMS.Unit.MultipleLanguage;

public class LanguageListService : ILanguageListService
{
	private readonly ILanguageListRepository _languageListRepository;

	private readonly ILanguageService _langService;

	public LanguageListService(ILanguageListRepository languageListRepository, ILanguageService langService)
	{
		_languageListRepository = languageListRepository;
		_langService = langService;
	}

	public async Task InitializeLanguageListAsync()
	{
		IReadOnlyCollection<CultureInfo> support = _langService.SupportCultures;
		IEnumerable<LanguageList> source = await _languageListRepository.GetAllAsync();
		List<LanguageList> list = new List<LanguageList>();
		foreach (CultureInfo culture in support)
		{
			if (!source.Any((LanguageList ll) => ll.LanguageType.Equals(culture.Name, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(new LanguageList
				{
					LanguageType = culture.Name,
					Name = culture.DisplayName,
					CreateDateTime = DateTime.Now,
					Enable = false
				});
			}
		}
		if (list.Count > 0)
		{
			await _languageListRepository.AddRangeAsync(list);
		}
	}

	public async Task<LanguageList?> GetLanguageListAsync(long id)
	{
		return await _languageListRepository.FindAsync(id);
	}

	public async Task<LanguageList?> GetLanguageListAsync(string languageType)
	{
		return await _languageListRepository.GetLanguageListAsync(languageType);
	}

	public async Task<IEnumerable<LanguageList>> GetLanguageListsAsync()
	{
		return await _languageListRepository.GetAllAsync();
	}

	public async Task<LanguageList> AddLanguageListAsync(string languageType, string name)
	{
		LanguageList languageList = new LanguageList
		{
			LanguageType = languageType,
			Name = name,
			CreateDateTime = DateTime.Now,
			Enable = false
		};
		await _languageListRepository.AddAsync(languageList);
		return languageList;
	}

	public async Task<bool> SwitchLanguageListAsync(long id)
	{
		LanguageList languageList = await _languageListRepository.FindAsync(id);
		if (languageList == null)
		{
			throw new Exception("Language list is not found!");
		}
		languageList.Enable = !languageList.Enable;
		await _languageListRepository.UpdateAsync(languageList);
		return languageList.Enable;
	}

	public async Task EditLanguageListAsync(long id, string languageType, string name)
	{
		LanguageList languageList = await _languageListRepository.FindAsync(id);
		if (languageList == null)
		{
			throw new Exception("Language list is not found!");
		}
		languageList.LanguageType = languageType;
		languageList.Name = name;
		await _languageListRepository.UpdateAsync(languageList);
	}

	public async Task DeleteLanguageListAsync(long id)
	{
		LanguageList languageList = await _languageListRepository.FindAsync(id);
		if (languageList != null)
		{
			await _languageListRepository.DeleteAsync(languageList);
		}
	}
}
