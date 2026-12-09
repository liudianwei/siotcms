using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Attributes;
using CMS.Framework.Repository;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using CMS.Unit.Trend.Services;

namespace CMS.Unit.Trend;

public class CurveService : BaseService<Curve, CurveDto, CurveCreateDto, CurveUpdateDto>, ICurveService, IBaseService<Curve, CurveDto, CurveCreateDto, CurveUpdateDto>
{
	private readonly VarService _varService;

	private readonly ICurveGroupRepository _curveGroupRepository;

	private readonly ICurveAnalysisRepository _curveAnalysisRepository;

	protected override Expression<Func<Curve, object>> OrderBySelector => (Curve e) => e.SortOrder;

	public CurveService(ICurveRepository curveRepository, IMapper mapper, ILanguageRoot root, ICurveGroupRepository curveGroupRepository, VarService varService, ICurveAnalysisRepository curveAnalysisRepository)
		: base((IRepository<Curve>)curveRepository, mapper, root)
	{
		_varService = varService ?? throw new ArgumentNullException("varService");
		_curveAnalysisRepository = curveAnalysisRepository;
		_curveGroupRepository = curveGroupRepository ?? throw new ArgumentNullException("curveGroupRepository");
	}

	public override async Task<CurveDto?> GetByIdAsync(int id)
	{
		CurveDto dto = await base.GetByIdAsync(id);
		if (dto == null)
		{
			return null;
		}
		await InitializeAnalysesAsync(new CurveDto[1] { dto });
		return dto;
	}

	public override async Task<IEnumerable<CurveDto>> GetListAsync()
	{
		IEnumerable<CurveDto> result = await base.GetListAsync();
		await InitializeAnalysesAsync(result);
		return result;
	}

	public override async Task<IEnumerable<CurveDto>> GetListAsync(IEnumerable<int> ids)
	{
		IEnumerable<CurveDto> result = await base.GetListAsync(ids);
		await InitializeAnalysesAsync(result);
		return result;
	}

	public async Task<IEnumerable<CurveDto>> GetByGroupIdAsync(int id)
	{
		IMapper mapper = _mapper;
		IEnumerable<CurveDto> result = mapper.Map<IEnumerable<CurveDto>>(await (from e in _repository.AsQueryable()
			where e.CurveGroupId == id
			select e).OrderBy(OrderBySelector).ToListAsync());
		await InitializeAnalysesAsync(result);
		return result;
	}

	public async Task<IEnumerable<CurveDto>> GetByGroupIdsAsync(IEnumerable<int> groupIds)
	{
		List<Curve> source = await (from e in _repository.AsQueryable()
			where groupIds.Contains(e.CurveGroupId)
			select e).OrderBy(OrderBySelector).ToListAsync();
		IEnumerable<CurveDto> result = _mapper.Map<IEnumerable<CurveDto>>(source);
		await InitializeAnalysesAsync(result);
		return result;
	}

	[Transactional]
	public async Task MoveAsync(CurveMoveDto dto)
	{
		IEnumerable<int>? curveIds = dto.CurveIds;
		if (curveIds != null && !curveIds.Any())
		{
			throw new ArgumentNullException("SourceCurveIds");
		}
		if (!dto.CurveGroupId.HasValue)
		{
			throw new ArgumentNullException("TargetCurveGroupId");
		}
		IEnumerable<CurveDto> sourceCurves = await GetListAsync(dto.CurveIds.ToArray());
		CurveGroup targetGroup = _curveGroupRepository.AsQueryable().FirstOrDefault((CurveGroup e) => e.Id == dto.CurveGroupId.Value);
		int num = (await GetByGroupIdAsync(dto.CurveGroupId.Value)).OrderBy((CurveDto e) => e.SortOrder).LastOrDefault()?.SortOrder ?? 0;
		if (!sourceCurves.Any() || targetGroup == null)
		{
			return;
		}
		foreach (CurveDto item in sourceCurves)
		{
			item.CurveGroupId = targetGroup.Id;
			num = (item.SortOrder = num + 1);
		}
		await UpdateAsync(_mapper.Map<IEnumerable<CurveUpdateDto>>(sourceCurves));
	}

	public Task<bool> IsNameExistsAsync(string name)
	{
		return Task.FromResult(Repository.AsQueryable().Count((Curve e) => e.Name == name) > 0);
	}

	public override void ValidateAdding(IEnumerable<CurveCreateDto> dtos)
	{
		base.ValidateAdding(dtos);
		ValidateCommon(dtos);
	}

	public override void ValidateUpdating(IEnumerable<CurveUpdateDto> dtos)
	{
		base.ValidateUpdating(dtos);
		ValidateCommon(dtos);
	}

	private void ValidateCommon(IEnumerable<CurveCreateDto> dtos)
	{
		CurveCreateDto curveCreateDto = (from e in dtos
			group e by new { e.Name }).FirstOrDefault(e => e.Count() > 1)?.FirstOrDefault();
		if (curveCreateDto != null)
		{
			throw new MySmartException(EExceptionType.AlreadyExist, "Curve:Name", curveCreateDto.Name);
		}
		Lazy<IEnumerable<CurveGroup>> lazy = new Lazy<IEnumerable<CurveGroup>>(() =>
		{
			IEnumerable<int> curveGroupIds = dtos.Collect((CurveCreateDto e) => e.CurveGroupId);
			return (from e in _curveGroupRepository.AsQueryable()
				where curveGroupIds.Contains(e.Id)
				select e).ToList();
		});
		Lazy<Curve[]> lazy2 = new Lazy<Curve[]>(() =>
		{
			IEnumerable<int> ids = dtos.OfType<CurveUpdateDto>().Collect((CurveUpdateDto e) => e.Id);
			return (from e in _repository.AsQueryable()
				where ids.Contains(e.Id)
				select e).ToArray();
		});
		Lazy<Curve[]> lazy3 = new Lazy<Curve[]>(() =>
		{
			IEnumerable<string> names = dtos.Collect((CurveCreateDto e) => e.Name);
			return (from e in _repository.AsQueryable()
				where names.Contains(e.Name)
				select e).ToArray();
		});
		foreach (CurveCreateDto dto in dtos)
		{
			CurveUpdateDto updateDto = dto as CurveUpdateDto;
			if (updateDto != null)
			{
				if (!lazy2.Value.Any((Curve e) => e.Id == updateDto.Id))
				{
					throw new MySmartException(EExceptionType.NotExist, "Curve:Id", updateDto.Id);
				}
				Curve exist = lazy3.Value.FirstOrDefault((Curve e) => e.CurveGroupId == dto.CurveGroupId && e.Id != updateDto.Id && string.Compare(e.Name, dto.Name, ignoreCase: true) == 0);
				if (exist != null && dtos.Any((CurveCreateDto e) => !dtos.OfType<CurveUpdateDto>().Any((CurveUpdateDto curveUpdateDto) => curveUpdateDto.Id == exist.Id) && string.Compare(e.Name, exist.Name, ignoreCase: true) == 0))
				{
					throw new MySmartException(EExceptionType.AlreadyExist, "Curve:Name", dto.Name);
				}
			}
			else if (lazy3.Value.Any((Curve e) => e.CurveGroupId == dto.CurveGroupId && string.Compare(e.Name, dto.Name, ignoreCase: true) == 0))
			{
				throw new MySmartException(EExceptionType.AlreadyExist, "Curve:Name", dto.Name);
			}
			if (!lazy.Value.Any((CurveGroup e) => e.Id == dto.CurveGroupId))
			{
				throw new MySmartException(EExceptionType.NotExist, "CurveGroup:Id", dto.CurveGroupId);
			}
			CheckNull(dto.Name, "Curve:Name");
			CheckNull(dto.Color, "Curve:Color");
			CheckNull(dto.TagName, "Curve:TagName");
			if (_varService.GetTag(dto.TagName) == null)
			{
				throw new MySmartException(EExceptionType.NotExist, "Curve:TagName", dto.TagName);
			}
			if (dto.Partition < 1)
			{
				throw new MySmartException("PositiveInteger", "Curve:Partition");
			}
			if (dto.YAxis < 1)
			{
				throw new MySmartException("PositiveInteger", "Curve:YAxis");
			}
		}
	}

	private async Task InitializeAnalysesAsync(IEnumerable<CurveDto> dtos)
	{
		IEnumerable<int> curveIds = dtos.Collect((CurveDto e) => e.Id);
		List<CurveAnalysis> source = await (from e in _curveAnalysisRepository.AsQueryable()
			where curveIds.Contains(e.CurveId)
			orderby e.SortOrder
			select e).ToListAsync();
		foreach (CurveDto dto in dtos)
		{
			foreach (CurveAnalysis item in source.Where((CurveAnalysis e) => e.CurveId == dto.Id).ToList())
			{
				dto.AnalysisIds.Add(item.Id);
				dto.AnalysisNames.Add(item.Name);
			}
		}
	}
}
