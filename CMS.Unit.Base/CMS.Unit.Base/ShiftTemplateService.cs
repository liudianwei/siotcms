using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.RuntimeDb.Models.Enums;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Dto;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.Log.Models;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Base;

public class ShiftTemplateService : IShiftTemplateService
{
	private readonly IShiftTemplateRepository _templateRepository;

	private readonly IShiftTemplateItemRepository _itemRepository;

	private readonly IShiftService _shiftService;

	private readonly IMediator _mediator;

	private readonly ILanguageRoot _lang;

	private readonly string _userName;

	public ShiftTemplateService(IShiftTemplateRepository templateRepository, IShiftTemplateItemRepository itemRepository, IShiftService shiftService, IMediator mediator, ILanguageRoot lang, IHttpContextAccessor httpContextAccessor)
	{
		_templateRepository = templateRepository;
		_itemRepository = itemRepository;
		_shiftService = shiftService;
		_mediator = mediator;
		_lang = lang;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<ShiftTemplateConfig> CreateAsync(ShiftTemplateConfig input)
	{
		if (string.IsNullOrWhiteSpace(input.Name))
		{
			throw new CMSArgumentException(_lang["Shift:Template:NameEmpty", Array.Empty<object>()]);
		}
		if (await _templateRepository.IsNameExistsAsync(input.Name))
		{
			throw new CMSArgumentException(_lang["Shift:Template:NameDuplicate", Array.Empty<object>()]);
		}
		if (input.Shifts.Length == 0)
		{
			throw new CMSArgumentException(_lang["Shift:Template:NoItem", Array.Empty<object>()]);
		}
		ShiftHelper.ValidateConfig(input, _lang);
		ShiftTemplate shiftTemplate = new ShiftTemplate
		{
			Id = Guid.NewGuid(),
			Name = input.Name,
			Description = input.Description
		};
		ShiftTemplate shiftTemplate2 = shiftTemplate;
		shiftTemplate2.Sort = await _templateRepository.GetMaxSortAsync() + 1;
		ShiftTemplate template = shiftTemplate;
		await _templateRepository.AddAsync(template);
		IEnumerable<ShiftTemplateItem> items = await AddItems(template.Id, input);
		ModuleLogAddDTO dto = new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:shift",
			Target = template.Name,
			Type = LogType.Add,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "Shift:Template:Add"
				}
			}
		};
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return ToTemplateConfig(template, items);
	}

	public async Task<ShiftTemplateConfig> UpdateAsync(ShiftTemplateConfig input)
	{
		if (string.IsNullOrWhiteSpace(input.Name))
		{
			throw new CMSArgumentException(_lang["Shift:Template:NameEmpty", Array.Empty<object>()]);
		}
		if (!input.Id.HasValue || input.Id == Guid.Empty)
		{
			throw new CMSArgumentException(_lang["Shift:Template:IdError", Array.Empty<object>()]);
		}
		ShiftTemplate template = await _templateRepository.FindAsync(input.Id);
		if (template == null)
		{
			throw new CMSArgumentException(_lang["Shift:Template:NotFound", Array.Empty<object>()]);
		}
		string oldName = template.Name;
		bool nameChanged = oldName != input.Name;
		bool flag = nameChanged;
		if (flag)
		{
			flag = await _templateRepository.IsNameExistsAsync(input.Name, template.Id);
		}
		if (flag)
		{
			throw new CMSArgumentException(_lang["Shift:Template:NameDuplicate", Array.Empty<object>()]);
		}
		if (input.Shifts.Length == 0)
		{
			throw new CMSArgumentException(_lang["Shift:Template:NoItem", Array.Empty<object>()]);
		}
		ShiftHelper.ValidateConfig(input, _lang);
		template.Name = input.Name;
		template.Description = input.Description;
		await _templateRepository.UpdateAsync(template);
		await _itemRepository.DeleteByTemplateAsync(template.Id);
		IEnumerable<ShiftTemplateItem> items = await AddItems(template.Id, input);
		ModuleLogDynamicParam moduleLogDynamicParam = new ModuleLogDynamicParam
		{
			Key = "Shift:Template:Edit"
		};
		if (nameChanged)
		{
			moduleLogDynamicParam.OldValues = new string[1] { oldName };
			moduleLogDynamicParam.NewValues = new string[1] { input.Name };
		}
		ModuleLogAddDTO dto = new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:shift",
			Target = template.Name,
			Type = LogType.Modify,
			DynamicParamList = new List<ModuleLogDynamicParam> { moduleLogDynamicParam }
		};
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return ToTemplateConfig(template, items);
	}

	public async Task DeleteAsync(Guid id)
	{
		ShiftTemplate template = await _templateRepository.FindAsync(id);
		if (template != null)
		{
			await _templateRepository.DeleteAsync(template);
			await _itemRepository.DeleteByTemplateAsync(id);
			ModuleLogAddDTO dto = new ModuleLogAddDTO
			{
				RecordTime = DateTime.Now,
				UserName = _userName,
				ModuleKey = "ModuleKey:shift",
				Target = template.Name,
				Type = LogType.Delete,
				DynamicParamList = new List<ModuleLogDynamicParam>
				{
					new ModuleLogDynamicParam
					{
						Key = "Shift:Template:Delete"
					}
				}
			};
			await _mediator.Send(new ModuleLogAddRequest(dto));
		}
	}

	public async Task<ShiftConfig> ApplyAsync(Guid id)
	{
		ShiftTemplate template = await _templateRepository.FindAsync(id);
		if (template == null)
		{
			throw new CMSArgumentException(_lang["Shift:Template:NotFound", Array.Empty<object>()]);
		}
		ShiftConfig config = ShiftHelper.ToShiftConfig(await _itemRepository.GetByTemplateAsync(id));
		await _shiftService.UpdateShiftConfigAsync(config, isLog: false);
		ModuleLogAddDTO dto = new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:shift",
			Target = template.Name,
			Type = LogType.Apply,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "Shift:Template:Apply"
				}
			}
		};
		await _mediator.Send(new ModuleLogAddRequest(dto));
		return await _shiftService.GetShiftConfigAsync();
	}

	public async Task<IEnumerable<ShiftTemplateConfig>> GetListAsync()
	{
		List<ShiftTemplateConfig> configs = new List<ShiftTemplateConfig>();
		List<ShiftTemplate> templates = (await _templateRepository.GetAllAsync()).ToList();
		List<ShiftTemplateItem> source = (await _itemRepository.GetAllAsync()).ToList();
		foreach (ShiftTemplate template in templates)
		{
			IEnumerable<ShiftTemplateItem> items = source.Where((ShiftTemplateItem p) => p.TemplateId == template.Id);
			ShiftTemplateConfig item = ToTemplateConfig(template, items);
			configs.Add(item);
		}
		return configs;
	}

	private async Task<IEnumerable<ShiftTemplateItem>> AddItems(Guid templateId, ShiftTemplateConfig input)
	{
		List<ShiftTemplateItem> shifts = input.Shifts.Select((ShiftTimeArray p) => new ShiftTemplateItem
		{
			Id = Guid.NewGuid(),
			TemplateId = templateId,
			Name = p.ShiftName,
			StartTime = p.StartTime.ToString(),
			EndTime = p.EndTime.ToString()
		}).ToList();
		await _itemRepository.AddRangeAsync(shifts);
		return shifts;
	}

	private static ShiftTemplateConfig ToTemplateConfig(ShiftTemplate template, IEnumerable<ShiftTemplateItem> items)
	{
		ShiftTemplateConfig shiftTemplateConfig = ShiftHelper.ToShiftTemplateConfig(items);
		shiftTemplateConfig.Id = template.Id;
		shiftTemplateConfig.Name = template.Name;
		shiftTemplateConfig.Description = template.Description;
		return shiftTemplateConfig;
	}
}
