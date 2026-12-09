using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.MultipleLanguage.Abstractions;
using CMS.Unit.MultipleLanguage.Models.Enums;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;

namespace CMS.Unit.Base;

public class ShiftMultipleLanguageService : IShiftMultipleLanguageService
{
	private const string MultipleLanguageAttachmentId = "c01b9aae-011d-b72c-5357-0119885d49e1";

	private readonly IMultipleLanguageService _multipleLanguageService;

	private readonly IShiftRepository _shiftRepository;

	private readonly IMappingRepository _mappingRepository;

	public ShiftMultipleLanguageService(IMultipleLanguageService multipleLanguageService, IShiftRepository shiftRepository, IMappingRepository mappingRepository)
	{
		_multipleLanguageService = multipleLanguageService;
		_shiftRepository = shiftRepository;
		_mappingRepository = mappingRepository;
	}

	public async Task SyncOriginalsAsync()
	{
		HashSet<string> set = new HashSet<string>();
		foreach (Shift item in await _shiftRepository.GetAllAsync())
		{
			set.Add(item.Name);
		}
		await _multipleLanguageService.SyncAsync(MappingType.None, "c01b9aae-011d-b72c-5357-0119885d49e1", set.ToArray());
	}

	public async Task InitializeAsync()
	{
		if (!(await HasSyncedAsync()))
		{
			await SyncOriginalsAsync();
		}
	}

	private async Task<bool> HasSyncedAsync()
	{
		return (await _mappingRepository.GetMappingsAsync(MappingType.None, "c01b9aae-011d-b72c-5357-0119885d49e1")).Count > 0;
	}
}
