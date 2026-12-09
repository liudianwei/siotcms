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
using CMS.Unit.Trend.Abstractions.Abstractions;
using CMS.Unit.Trend.Abstractions.CurveAnalysis;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;

namespace CMS.Unit.Trend.Services;

public class CurveAnalysisService : BaseService<CurveAnalysis, CurveAnalysisDto, CurveAnalysisCreateDto, CurveAnalysisUpdateDto>, ICurveAnalysisService, IBaseService<CurveAnalysis, CurveAnalysisDto, CurveAnalysisCreateDto, CurveAnalysisUpdateDto>
{
	private readonly ICurveRepository _curveRepository;

	protected override Expression<Func<CurveAnalysis, object>> OrderBySelector => (CurveAnalysis e) => e.SortOrder;

	public CurveAnalysisService(ICurveAnalysisRepository repository, IMapper mapper, ILanguageRoot root, ICurveRepository curveRepository)
		: base((IRepository<CurveAnalysis>)repository, mapper, root)
	{
		_curveRepository = curveRepository;
	}

	public async Task<IEnumerable<CurveAnalysisDto>> GetListByCurveAsync(int curveId)
	{
		List<CurveAnalysis> source = await (from e in _repository.AsQueryable()
			where e.CurveId == curveId
			select e).OrderBy(OrderBySelector).ToListAsync();
		return _mapper.Map<IEnumerable<CurveAnalysisDto>>(source);
	}

	[Transactional]
	public async Task CopyAsync(CurveAnalysisCopyDto dto)
	{
		List<CurveAnalysis> sourceEntities = await (from e in _repository.AsQueryable()
			where e.CurveId == dto.SourceCurveId
			select e).ToListAsync();
		if (sourceEntities.Count == 0)
		{
			throw new MySmartException("CurveAnalysis:EmptySource");
		}
		List<Curve> targetCurves = await (from e in _curveRepository.AsQueryable()
			where dto.TargetCurveIds.Contains(e.Id)
			select e).ToListAsync();
		if (targetCurves.Count == 0)
		{
			throw new MySmartException("CurveAnalysis:TargetCurveNotFound");
		}
		List<CurveAnalysis> entities = await (from e in _repository.AsQueryable()
			where dto.TargetCurveIds.Contains(e.CurveId)
			select e).ToListAsync();
		await _repository.DeleteRangeAsync(entities);
		List<CurveAnalysis> list = new List<CurveAnalysis>();
		foreach (Curve item in targetCurves)
		{
			foreach (CurveAnalysis item2 in sourceEntities)
			{
				CurveAnalysis curveAnalysis = _mapper.Map<CurveAnalysis>(item2);
				curveAnalysis.CurveId = item.Id;
				curveAnalysis.Id = 0;
				curveAnalysis.CreateTime = DateTime.Now;
				curveAnalysis.UpdateTime = DateTime.Now;
				list.Add(curveAnalysis);
			}
		}
		await _repository.AddRangeAsync(list);
	}

	public override void ValidateAdding(IEnumerable<CurveAnalysisCreateDto> dtos)
	{
		foreach (CurveAnalysisCreateDto dto in dtos.ToList())
		{
			if (_repository.AsQueryable().FirstOrDefault((CurveAnalysis e) => e.CurveId == dto.CurveId && e.Name == dto.Name) != null)
			{
				throw new MySmartException(EExceptionType.AlreadyExist, "CurveAnalysis:Name", dto.Name);
			}
		}
	}

	public override void ValidateUpdating(IEnumerable<CurveAnalysisUpdateDto> dtos)
	{
		foreach (CurveAnalysisUpdateDto dto in dtos.ToList())
		{
			if (_repository.AsQueryable().FirstOrDefault((CurveAnalysis e) => e.CurveId == dto.CurveId && e.Name == dto.Name && e.Id != dto.Id) != null)
			{
				throw new MySmartException(EExceptionType.AlreadyExist, "CurveAnalysis:Name", dto.Name);
			}
		}
	}
}
