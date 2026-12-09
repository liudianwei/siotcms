using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using CMS.Unit.Trend.Services;

namespace CMS.Unit.Trend;

public class CurveGroupService : BaseService<CurveGroup, CurveGroupDto, CurveGroupCreateDto, CurveGroupUpdateDto>, ICurveGroupService, IBaseService<CurveGroup, CurveGroupDto, CurveGroupCreateDto, CurveGroupUpdateDto>
{
	private readonly VarService _varService;

	private readonly List<string> FreqUnitAllowValues = new List<string> { "ms", "s", "min", "h" };

	private readonly ICurveBusinessLabelService _curveBusinessLabelService;

	private readonly ICurveService _curveService;

	private readonly ICurveBusinessLabelTableService _trendBusinessLabelService;

	private readonly ICurveGroupTriggerRepository _curveGroupTriggerRepository;

	protected override Expression<Func<CurveGroup, object>> OrderBySelector => (CurveGroup e) => e.SortOrder;

	public CurveGroupService(ICurveGroupRepository curveGroupRepository, ICurveBusinessLabelService curveBusinessLabelService, ICurveService curveService, ICurveBusinessLabelTableService trendBusinessLabelService, VarService varService, IMapper mapper, ILanguageRoot root, ICurveGroupTriggerRepository curveGroupTriggerRepository)
		: base((IRepository<CurveGroup>)curveGroupRepository, mapper, root)
	{
		_varService = varService ?? throw new ArgumentNullException("varService");
		_curveBusinessLabelService = curveBusinessLabelService ?? throw new ArgumentNullException("curveBusinessLabelService");
		_curveService = curveService ?? throw new ArgumentNullException("curveService");
		_trendBusinessLabelService = trendBusinessLabelService ?? throw new ArgumentNullException("trendBusinessLabelService");
		_curveGroupTriggerRepository = curveGroupTriggerRepository ?? throw new ArgumentNullException("curveGroupTriggerRepository");
	}

	[Transactional]
	public async Task<IEnumerable<CurveGroupDto>> GetListAsync(string? keyword)
	{
		keyword = keyword?.Trim();
		IEnumerable<CurveGroupDto> curveGroups = await GetListAsync();
		IEnumerable<CurveDto> curves = await _curveService.GetListAsync();
		List<CurveGroupDto> list = curveGroups.Select((CurveGroupDto e) =>
		{
			e.Curves = curves.Where((CurveDto f) => f.CurveGroupId == e.Id);
			return e;
		}).ToList();
		if (!string.IsNullOrEmpty(keyword))
		{
			list = list.Where((CurveGroupDto e) =>
			{
				if (e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				e.Curves = e.Curves.Where((CurveDto curveDto) => curveDto.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
				return e.Curves.Any();
			}).ToList();
		}
		return list;
	}

	[Transactional]
	public async Task SaveAsync(CurveGroupCompleteDto dto)
	{
		if (dto.CurveGroupToUpdate != null)
		{
			CurveGroupDto curveGroupDto = await UpdateAsync(dto.CurveGroupToUpdate);
			dto.CurveGroupId = curveGroupDto.Id;
		}
		if (dto.CurveGroupToSave != null)
		{
			CurveGroupDto curveGroupDto2 = await AddAsync(dto.CurveGroupToSave);
			dto.CurveGroupId = curveGroupDto2.Id;
		}
		List<CurveBusinessLabel> oldConfig = await (from e in _curveBusinessLabelService.Repository.AsQueryable()
			where e.CurveGroupId == dto.CurveGroupId
			select e).ToListAsync();
		if (dto.CurveBusinessLabelToDelete?.Any() ?? false)
		{
			await _curveBusinessLabelService.DeleteAsync(dto.CurveBusinessLabelToDelete);
		}
		if (dto.CurveBusinessLabelToUpdate?.Any() ?? false)
		{
			await _curveBusinessLabelService.UpdateAsync(dto.CurveBusinessLabelToUpdate);
		}
		if (dto.CurveBusinessLabelToSave?.Any() ?? false)
		{
			foreach (CurveBusinessLabelCreateDto item in dto.CurveBusinessLabelToSave)
			{
				item.CurveGroupId = dto.CurveGroupId;
			}
			await _curveBusinessLabelService.AddAsync(dto.CurveBusinessLabelToSave);
		}
		if ((await _curveBusinessLabelService.GetByGroupIdAsync(dto.CurveGroupId)).Count((CurveBusinessLabelDto e) => e.IsRealTime) > 1)
		{
			throw new MySmartException("CurveBusinessLabel:IsRealTimeInvalid", "CurveBusinessLabel:IsRealTime");
		}
		await _trendBusinessLabelService.SyncDataPipelinesAsync(dto.CurveGroupId, keepStatus: true, oldConfig);
	}

	[Transactional]
	public async Task<CurveGroupDto?> CopyAsync(int curveGroupId)
	{
		List<CurveGroupDto> list = (await GetListAsync()).ToList();
		CurveGroupDto exist = list.FirstOrDefault((CurveGroupDto e) => e.Id == curveGroupId);
		if (exist == null)
		{
			throw new MySmartException(EExceptionType.NotExist, "CurveGroup:Id", curveGroupId);
		}
		exist.Id = 0;
		exist.Name = GetCopyName(exist, list);
		exist.SortOrder++;
		List<CurveGroupDto> list2 = new List<CurveGroupDto>();
		int num = 1;
		foreach (CurveGroupDto item in list.Skip(list.IndexOf(exist) + 1))
		{
			item.SortOrder = exist.SortOrder + num++;
			list2.Add(item);
		}
		await Repository.UpdateRangeAsync(_mapper.Map<List<CurveGroup>>(list2));
		CurveGroup copy = await Repository.AddAsync(_mapper.Map<CurveGroup>(exist));
		IEnumerable<CurveDto> enumerable = await _curveService.GetByGroupIdAsync(curveGroupId);
		foreach (CurveDto item2 in enumerable)
		{
			item2.Id = 0;
			item2.CurveGroupId = copy.Id;
		}
		await _curveService.Repository.AddRangeAsync(_mapper.Map<IEnumerable<Curve>>(enumerable));
		IEnumerable<CurveBusinessLabelDto> enumerable2 = await _curveBusinessLabelService.GetByGroupIdAsync(curveGroupId);
		foreach (CurveBusinessLabelDto item3 in enumerable2)
		{
			item3.Id = 0;
			item3.CurveGroupId = copy.Id;
		}
		await _curveBusinessLabelService.Repository.AddRangeAsync(_mapper.Map<IEnumerable<CurveBusinessLabel>>(enumerable2));
		await _trendBusinessLabelService.SyncDataPipelinesAsync(copy.Id, keepStatus: true);
		return _mapper.Map<CurveGroupDto>(copy);
	}

	[Transactional]
	public async Task SyncAsync(CurveSyncDto dto)
	{
		if (!(dto.CurveGroupIds?.Any() ?? false) || !(dto.CurveBusinessLabels?.Any() ?? false))
		{
			return;
		}
		dto.CurveGroupIds = dto.CurveGroupIds.Distinct();
		List<CurveBusinessLabel> curceBusinessLabels = await (from e in _curveBusinessLabelService.Repository.AsQueryable()
			where dto.CurveGroupIds.Contains(e.CurveGroupId)
			select e).ToListAsync();
		foreach (int curveGroupId in dto.CurveGroupIds)
		{
			CurveGroupCompleteDto curveGroupCompleteDto = new CurveGroupCompleteDto(init: true)
			{
				CurveGroupId = curveGroupId
			};
			List<CurveBusinessLabel> source = curceBusinessLabels.Where((CurveBusinessLabel e) => e.CurveGroupId == curveGroupId).ToList();
			foreach (CurveBusinessLabelDto curveBusinessLabel2 in dto.CurveBusinessLabels)
			{
				if (curveBusinessLabel2.CurveGroupId == curveGroupId)
				{
					continue;
				}
				CurveBusinessLabelDto copy = _mapper.Map<CurveBusinessLabelDto>(curveBusinessLabel2);
				CurveBusinessLabel curveBusinessLabel = source.FirstOrDefault((CurveBusinessLabel e) => e.Name == copy.Name);
				if (curveBusinessLabel == null)
				{
					int num = (from e in source.Select((CurveBusinessLabel e) => e.SortOrder).Concat(curveGroupCompleteDto.CurveBusinessLabelToSave.Select((CurveBusinessLabelCreateDto e) => e.SortOrder))
						orderby e
						select e).LastOrDefault();
					copy.SortOrder = num + 1;
				}
				else
				{
					copy.SortOrder = curveBusinessLabel.SortOrder;
					copy.Id = curveBusinessLabel.Id;
				}
				copy.CurveGroupId = curveGroupId;
				if (copy.IsRealTime && (source.Any((CurveBusinessLabel e) => e.IsRealTime && e.SortOrder < copy.SortOrder) || curveGroupCompleteDto.CurveBusinessLabelToSave.Concat(curveGroupCompleteDto.CurveBusinessLabelToUpdate).Any((CurveBusinessLabelCreateDto e) => e.IsRealTime && e.SortOrder < copy.SortOrder)))
				{
					copy.IsRealTime = false;
				}
				if (curveBusinessLabel == null)
				{
					curveGroupCompleteDto.CurveBusinessLabelToSave.Add(_mapper.Map<CurveBusinessLabelCreateDto>(copy));
				}
				else
				{
					curveGroupCompleteDto.CurveBusinessLabelToUpdate.Add(_mapper.Map<CurveBusinessLabelUpdateDto>(copy));
				}
			}
			await SaveAsync(curveGroupCompleteDto);
		}
	}

	[Transactional]
	public async Task SortAsync(CurveGroupSortDto dto)
	{
		List<CurveGroupDto> list = (await GetListAsync()).ToList();
		CurveGroupDto curveGroupDto = list.FirstOrDefault((CurveGroupDto e) => e.Id == dto.CurveGroupId);
		if (curveGroupDto == null)
		{
			throw new MySmartException(EExceptionType.NotExist, "CurveGroup:Id", dto.CurveGroupId);
		}
		CurveGroupDto curveGroupDto2 = list.FirstOrDefault((CurveGroupDto e) => e.Id == dto.UnderWhichCurveGroupId);
		List<CurveGroupDto> list2 = new List<CurveGroupDto>();
		curveGroupDto.SortOrder = ((curveGroupDto2 == null) ? 1 : (++curveGroupDto2.SortOrder));
		list2.Add(curveGroupDto);
		int num = 1;
		foreach (CurveGroupDto item in list.Skip(list.IndexOf(curveGroupDto2) + 1))
		{
			if (item != curveGroupDto)
			{
				item.SortOrder = curveGroupDto.SortOrder + num++;
				list2.Add(item);
			}
		}
		await Repository.UpdateRangeAsync(_mapper.Map<List<CurveGroup>>(list2));
	}

	[Transactional]
	public override async Task DeleteAsync(IEnumerable<int> ids)
	{
		List<CurveBusinessLabel> entities = await (from e in _curveBusinessLabelService.Repository.AsQueryable()
			where ids.Contains(e.CurveGroupId)
			select e).ToListAsync();
		await _curveBusinessLabelService.DeleteAsync(entities);
		List<Curve> entities2 = await (from e in _curveService.Repository.AsQueryable()
			where ids.Contains(e.CurveGroupId)
			select e).ToListAsync();
		await _curveService.DeleteAsync(entities2);
		List<CurveGroupTrigger> entities3 = await (from e in _curveGroupTriggerRepository.AsQueryable()
			where ids.Contains(e.CurveGroupId)
			select e).ToListAsync();
		await _curveGroupTriggerRepository.DeleteRangeAsync(entities3);
		await base.DeleteAsync(ids);
		foreach (int id in ids)
		{
			await _trendBusinessLabelService.SyncDataPipelinesAsync(id);
		}
	}

	private string GetCopyName(CurveGroupDto curveGroup, IEnumerable<CurveGroupDto> curveGroups)
	{
		string name = curveGroup.Name + " - " + Root("Copy");
		if (curveGroups.Any((CurveGroupDto e) => e.Name == name))
		{
			int num = 2;
			string nextName;
			while (true)
			{
				nextName = $"{name} ({num++})";
				if (!curveGroups.Any((CurveGroupDto e) => e.Name == nextName))
				{
					break;
				}
			}
			name = nextName;
		}
		return name;
	}

	public override void ValidateAdding(IEnumerable<CurveGroupCreateDto> dtos)
	{
		base.ValidateAdding(dtos);
		ValidateCommon(dtos);
	}

	public override void ValidateUpdating(IEnumerable<CurveGroupUpdateDto> dtos)
	{
		base.ValidateUpdating(dtos);
		ValidateCommon(dtos);
	}

	private void ValidateCommon(IEnumerable<CurveGroupCreateDto> dtos)
	{
		CurveGroupCreateDto curveGroupCreateDto = (from e in dtos
			group e by e.Name).FirstOrDefault((IGrouping<string, CurveGroupCreateDto> e) => e.Count() > 1)?.FirstOrDefault();
		if (curveGroupCreateDto != null)
		{
			throw new MySmartException(EExceptionType.AlreadyExist, "CurveGroup:Name", curveGroupCreateDto.Name);
		}
		Lazy<CurveGroup[]> lazy = new Lazy<CurveGroup[]>(() =>
		{
			IEnumerable<int> ids = dtos.OfType<CurveGroupUpdateDto>().Collect((CurveGroupUpdateDto e) => e.Id);
			return (from e in _repository.AsQueryable()
				where ids.Contains(e.Id)
				select e).ToArray();
		});
		Lazy<CurveGroup[]> lazy2 = new Lazy<CurveGroup[]>(() =>
		{
			IEnumerable<string> names = dtos.Collect((CurveGroupCreateDto e) => e.Name);
			return (from e in _repository.AsQueryable()
				where names.Contains(e.Name)
				select e).ToArray();
		});
		foreach (CurveGroupCreateDto dto in dtos)
		{
			CheckNull(dto.Name, "CurveGroup:Name");
			CurveGroupUpdateDto updateDto = dto as CurveGroupUpdateDto;
			if (updateDto != null)
			{
				if (!lazy.Value.Any((CurveGroup e) => e.Id == updateDto.Id))
				{
					throw new MySmartException(EExceptionType.NotExist, "CurveGroup:Id", updateDto.Id);
				}
				CurveGroup exist = lazy2.Value.FirstOrDefault((CurveGroup e) => string.Compare(e.Name, dto.Name, ignoreCase: true) == 0);
				if (exist != null && dtos.Any((CurveGroupCreateDto e) => !dtos.OfType<CurveGroupUpdateDto>().Any((CurveGroupUpdateDto curveGroupUpdateDto) => curveGroupUpdateDto.Id == exist.Id) && string.Compare(e.Name, exist.Name, ignoreCase: true) == 0))
				{
					throw new MySmartException(EExceptionType.AlreadyExist, "CurveGroup:Name", dto.Name);
				}
			}
			else if (lazy2.Value.Any((CurveGroup e) => string.Compare(e.Name, dto.Name, ignoreCase: true) == 0))
			{
				throw new MySmartException(EExceptionType.AlreadyExist, "CurveGroup:Name", dto.Name);
			}
			Validate(dto.RealTimeRenderFreq, dto.RealTimeRenderFreqUnit);
			if (dto.RealTimeSignalEnabled)
			{
				Validate(dto.RealTimeRenderSignal, dto.RealTimeRenderSignalRule, "CurveGroup:RealTimeRenderSignal", "CurveGroup:RealTimeRenderSignalRule");
				Validate(dto.RealTimeClearSignal, dto.RealTimeClearSignalRule, "CurveGroup:RealTimeClearSignal", "CurveGroup:RealTimeClearSignalRule");
			}
		}
	}

	private bool Validate(int value, string? unit)
	{
		if (string.IsNullOrEmpty(unit) || !FreqUnitAllowValues.Contains(unit))
		{
			throw new MySmartException(EExceptionType.AllowValues, "CurveGroup:RealTimeRenderFreq", string.Join("|", FreqUnitAllowValues));
		}
		if (unit == FreqUnitAllowValues[0] && value % 50 != 0)
		{
			throw new MySmartException("CurveGroup:RealTimeRenderFreqInvalid", "CurveGroup:RealTimeRenderFreq");
		}
		return true;
	}

	private bool Validate(string? tagName, ESignalRule? rule, string tagErrorKey, string ruleErrorKey)
	{
		CheckNull(tagName, tagErrorKey);
		VariableInfo tag = _varService.GetTag(tagName);
		if (tag == null)
		{
			throw new MySmartException(EExceptionType.NotExist, tagErrorKey, tagName);
		}
		if (!rule.IsValid())
		{
			throw new MySmartException(EExceptionType.AllowValues, ruleErrorKey, string.Join("|", from e in ServiceUtils.GetList<ESignalRule>()
				select e.Item1.GetHashCode() + ":" + Root("CurveGroup:" + e.Item2)));
		}
		if ((rule == ESignalRule.BeTrue || rule == ESignalRule.BeFalse || rule == ESignalRule.TrueFalseChanged) && !ServiceUtils.IsBool(tag))
		{
			throw new MySmartException("CurveGroup:SignalInvalid", Root("CurveGroup:" + ((Enum)rule).GetDescription()));
		}
		return true;
	}
}
