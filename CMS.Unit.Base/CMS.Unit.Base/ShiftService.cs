using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Project.Abstractions;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Dto;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Base;

public class ShiftService : IShiftService
{
	private readonly IShiftRepository _shiftRepository;

	private readonly IProjectServiceRunner _runner;

	private readonly IMediator _mediator;

	private readonly IShiftMultipleLanguageService _shiftMultipleLanguageService;

	private readonly ILanguageRoot _lang;

	private readonly string _userName;

	public ShiftService(IShiftRepository shiftRepository, IProjectServiceRunner runner, ILanguageRoot lang, IMediator mediator, IShiftMultipleLanguageService shiftMultipleLanguageService, IHttpContextAccessor httpContextAccessor)
	{
		_shiftRepository = shiftRepository;
		_runner = runner;
		_lang = lang;
		_mediator = mediator;
		_shiftMultipleLanguageService = shiftMultipleLanguageService;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<ShiftConfig> GetShiftConfigAsync()
	{
		return ShiftHelper.ToShiftConfig(await _shiftRepository.GetAllAsync());
	}

	public async Task<ShiftConfig> UpdateShiftConfigAsync(ShiftConfig shiftConfig, bool isLog = true)
	{
		ShiftHelper.ValidateConfig(shiftConfig, _lang);
		IEnumerable<Shift> entities = await _shiftRepository.GetAllAsync();
		await _shiftRepository.DeleteRangeAsync(entities);
		if (shiftConfig.Shifts != null && shiftConfig.Shifts.Length != 0)
		{
			IEnumerable<Shift> enumerable = shiftConfig.Shifts.Select((ShiftTimeArray p) => new Shift
			{
				Name = p.ShiftName,
				StartTime = p.StartTime.ToString(),
				EndTime = p.EndTime.ToString()
			});
			foreach (Shift item in enumerable)
			{
				await _shiftRepository.AddAsync(item);
			}
		}
		await _runner.ReloadServiceAsync("var");
		await _runner.ReloadServiceAsync("Pedestal_DeviceStats");
		await _shiftMultipleLanguageService.SyncOriginalsAsync();
		if (isLog)
		{
			ModuleLogAddDTO dto = new ModuleLogAddDTO
			{
				RecordTime = DateTime.Now,
				UserName = _userName,
				ModuleKey = "ModuleKey:shift",
				Target = _lang["ModuleKey:shift", Array.Empty<object>()],
				Type = LogType.Modify,
				DynamicParamList = new List<ModuleLogDynamicParam>
				{
					new ModuleLogDynamicParam
					{
						Key = "Shift:Edit"
					}
				}
			};
			await _mediator.Send(new ModuleLogAddRequest(dto));
		}
		return await GetShiftConfigAsync();
	}
}
