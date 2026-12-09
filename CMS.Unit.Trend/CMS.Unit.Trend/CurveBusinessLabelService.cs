using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Ao.Lang;
using AutoMapper;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;
using CMS.Unit.Trend.Services;

namespace CMS.Unit.Trend;

public class CurveBusinessLabelService : BaseService<CurveBusinessLabel, CurveBusinessLabelDto, CurveBusinessLabelCreateDto, CurveBusinessLabelUpdateDto>, ICurveBusinessLabelService, IBaseService<CurveBusinessLabel, CurveBusinessLabelDto, CurveBusinessLabelCreateDto, CurveBusinessLabelUpdateDto>
{
	private readonly VarService _varService;

	private readonly ICurveGroupRepository _curveGroupRepository;

	protected override Expression<Func<CurveBusinessLabel, object>> OrderBySelector => (CurveBusinessLabel e) => e.SortOrder;

	public CurveBusinessLabelService(ICurveBusinessLabelRepository curveBusinessLabelRepository, ICurveGroupRepository curveGroupRepository, VarService varService, IMapper mapper, ILanguageRoot root)
		: base((IRepository<CurveBusinessLabel>)curveBusinessLabelRepository, mapper, root)
	{
		_varService = varService ?? throw new ArgumentNullException("varService");
		_curveGroupRepository = curveGroupRepository ?? throw new ArgumentNullException("curveGroupRepository");
	}

	public async Task<IEnumerable<CurveBusinessLabelDto>> GetByGroupIdAsync(int id)
	{
		IMapper mapper = _mapper;
		return mapper.Map<IEnumerable<CurveBusinessLabelDto>>(await ((ICurveBusinessLabelRepository)_repository).GetByCurveGroupIdAsyc(id));
	}

	public async Task<IEnumerable<CurveBusinessLabelDto>> GetByGroupIdsAsync(IEnumerable<int> groupIds)
	{
		IMapper mapper = _mapper;
		return mapper.Map<IEnumerable<CurveBusinessLabelDto>>(await ((ICurveBusinessLabelRepository)_repository).GetByCurveGroupIdsAsync(groupIds));
	}

	public override void ValidateAdding(IEnumerable<CurveBusinessLabelCreateDto> dtos)
	{
		base.ValidateAdding(dtos);
		ValidateCommon(dtos);
	}

	public override void ValidateUpdating(IEnumerable<CurveBusinessLabelUpdateDto> dtos)
	{
		base.ValidateUpdating(dtos);
		ValidateCommon(dtos);
	}

	private void ValidateCommon(IEnumerable<CurveBusinessLabelCreateDto> dtos)
	{
		CurveBusinessLabelCreateDto curveBusinessLabelCreateDto = (from e in dtos
			group e by new { e.Name, e.CurveGroupId }).FirstOrDefault(e => e.Count() > 1)?.FirstOrDefault();
		if (curveBusinessLabelCreateDto != null)
		{
			throw new MySmartException(EExceptionType.AlreadyExist, "CurveBusinessLabel:Name", curveBusinessLabelCreateDto.Name);
		}
		Lazy<CurveGroup[]> lazy = new Lazy<CurveGroup[]>(() =>
		{
			IEnumerable<int> curveGroupIds = dtos.Collect((CurveBusinessLabelCreateDto e) => e.CurveGroupId);
			return (from e in _curveGroupRepository.AsQueryable()
				where curveGroupIds.Contains(e.Id)
				select e).ToArray();
		});
		Lazy<CurveBusinessLabel[]> lazy2 = new Lazy<CurveBusinessLabel[]>(() =>
		{
			IEnumerable<string> names = dtos.Collect((CurveBusinessLabelCreateDto e) => e.Name);
			return (from e in _repository.AsQueryable()
				where names.Contains(e.Name)
				select e).ToArray();
		});
		Lazy<CurveBusinessLabel[]> lazy3 = new Lazy<CurveBusinessLabel[]>(() =>
		{
			IEnumerable<int> ids = dtos.OfType<CurveBusinessLabelUpdateDto>().Collect((CurveBusinessLabelUpdateDto e) => e.Id);
			return (from e in _repository.AsQueryable()
				where ids.Contains(e.Id)
				select e).ToArray();
		});
		foreach (CurveBusinessLabelCreateDto dto in dtos)
		{
			CurveBusinessLabelUpdateDto updateDto = dto as CurveBusinessLabelUpdateDto;
			if (updateDto != null)
			{
				if (!lazy3.Value.Any((CurveBusinessLabel e) => e.Id == updateDto.Id))
				{
					throw new MySmartException(EExceptionType.NotExist, "CurveBusinessLabel:Id", updateDto.Id);
				}
				CurveBusinessLabel exist = lazy2.Value.FirstOrDefault((CurveBusinessLabel e) => e.CurveGroupId == dto.CurveGroupId && e.Id != updateDto.Id && string.Compare(e.Name, dto.Name, ignoreCase: true) == 0);
				if (exist != null && dtos.Any((CurveBusinessLabelCreateDto e) => !dtos.OfType<CurveBusinessLabelUpdateDto>().Any((CurveBusinessLabelUpdateDto curveBusinessLabelUpdateDto) => curveBusinessLabelUpdateDto.Id == exist.Id) && string.Compare(e.Name, exist.Name, ignoreCase: true) == 0))
				{
					throw new MySmartException(EExceptionType.AlreadyExist, "CurveBusinessLabel:Name", dto.Name);
				}
			}
			else if (lazy2.Value.Any((CurveBusinessLabel e) => e.CurveGroupId == dto.CurveGroupId && string.Compare(e.Name, dto.Name, ignoreCase: true) == 0))
			{
				throw new MySmartException(EExceptionType.AlreadyExist, "CurveBusinessLabel:Name", dto.Name);
			}
			if (!lazy.Value.Any((CurveGroup e) => e.Id == dto.CurveGroupId))
			{
				throw new MySmartException(EExceptionType.NotExist, "CurveGroup:Id", dto.CurveGroupId);
			}
			CheckNull(dto.Name, "CurveBusinessLabel:Name");
			CheckNull(dto.TagName, "CurveBusinessLabel:TagName");
			VariableInfo tag = _varService.GetTag(dto.TagName);
			if (tag == null)
			{
				throw new MySmartException(EExceptionType.NotExist, "CurveBusinessLabel:TagName", dto.TagName);
			}
			dto.SetType(ServiceUtils.GetType(tag));
			if (!dto.Type.IsValid())
			{
				throw new MySmartException(EExceptionType.AllowValues, "CurveBusinessLabel:Type", string.Join("|", from e in ServiceUtils.GetList<EBusinessLabelType>()
					select e.Item1.GetHashCode() + ":" + Root("CurveBusinessLabel:" + e.Item2)));
			}
		}
	}
}
