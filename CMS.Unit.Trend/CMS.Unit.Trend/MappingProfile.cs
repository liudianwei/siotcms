using AutoMapper;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Abstractions.CurveAnalysis;
using CMS.Unit.Trend.Models;

namespace CMS.Unit.Trend;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<CurveGroupDto, CurveGroup>();
		CreateMap<CurveGroupCreateDto, CurveGroup>();
		CreateMap<CurveGroupUpdateDto, CurveGroup>();
		CreateMap<CurveDto, Curve>();
		CreateMap<CurveCreateDto, Curve>();
		CreateMap<CurveUpdateDto, Curve>();
		CreateMap<CurveBusinessLabelDto, CurveBusinessLabel>();
		CreateMap<CurveBusinessLabelCreateDto, CurveBusinessLabel>();
		CreateMap<CurveBusinessLabelUpdateDto, CurveBusinessLabel>();
		CreateMap<CurveAnalysisCreateDto, CurveAnalysis>();
		CreateMap<CurveAnalysisUpdateDto, CurveAnalysis>();
		CreateMap<CurveGroup, CurveGroupDto>();
		CreateMap<Curve, CurveDto>();
		CreateMap<CurveBusinessLabel, CurveBusinessLabelDto>();
		CreateMap<CurveAnalysis, CurveAnalysisDto>();
		CreateMap<CurveGroupDto, CurveGroupCreateDto>();
		CreateMap<CurveGroupDto, CurveGroupUpdateDto>();
		CreateMap<CurveDto, CurveCreateDto>();
		CreateMap<CurveDto, CurveUpdateDto>();
		CreateMap<CurveBusinessLabelDto, CurveBusinessLabelCreateDto>();
		CreateMap<CurveBusinessLabelDto, CurveBusinessLabelUpdateDto>();
		CreateMap<CurveAnalysis, CurveAnalysis>();
	}
}
