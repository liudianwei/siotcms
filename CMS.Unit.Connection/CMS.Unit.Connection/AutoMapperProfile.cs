using AutoMapper;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.GlobalParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using CMS.Unit.Connection.Models.Entities.Apis;

namespace CMS.Unit.Connection;

public class AutoMapperProfile : Profile
{
	public AutoMapperProfile()
	{
		CreateMap<ApiServiceConfigCreateDto, ApiServiceConfig>();
		CreateMap<ApiServiceConfigUpdateDto, ApiServiceConfig>();
		CreateMap<ApiServiceConfig, ApiServiceConfigDto>();
		CreateMap<GlobalParameterCreateDto, GlobalParameter>();
		CreateMap<GlobalParameterUpdateDto, GlobalParameter>();
		CreateMap<GlobalParameterFullSaveDto, GlobalParameter>();
		CreateMap<GlobalParameterFullSaveDto, GlobalParameterDto>();
		CreateMap<GlobalParameter, GlobalParameterDto>();
		CreateMap<GlobalParameterDto, GlobalParameterUpdateDto>();
		CreateMap<ApiDebugDto, ApiConfigUpdateDto>();
		CreateMap<ApiConfigCreateDto, ApiConfig>();
		CreateMap<ApiConfigCreateDto, ApiConfigUpdateDto>();
		CreateMap<ApiConfigUpdateDto, ApiConfig>();
		CreateMap<ApiConfig, ApiConfigDto>();
		CreateMap<ApiConfig, ApiConfigImportDto>();
		CreateMap<ApiConfigImportDto, ApiConfigCreateDto>().ForMember((ApiConfigCreateDto dest) => dest.RequestContentType, (IMemberConfigurationExpression<ApiConfigImportDto, ApiConfigCreateDto, string> opt) =>
		{
			opt.MapFrom((ApiConfigImportDto src) => src.RequestContentType ?? string.Empty);
		});
		CreateMap<ApiConfigImportDto, ApiConfigUpdateDto>().ForMember((ApiConfigUpdateDto dest) => dest.RequestContentType, (IMemberConfigurationExpression<ApiConfigImportDto, ApiConfigUpdateDto, string> opt) =>
		{
			opt.MapFrom((ApiConfigImportDto src) => src.RequestContentType ?? string.Empty);
		});
		CreateMap<ApiParameterCreateDto, ApiParameter>();
		CreateMap<ApiParameterCreateDto, ApiParameterUpdateDto>();
		CreateMap<ApiParameterUpdateDto, ApiParameter>();
		CreateMap<ApiParameter, ApiParameterDto>();
		CreateMap<ApiParameter, ApiParameterTreeNodeDto>();
		CreateMap<ApiParameter, ApiParameterImportDto>();
		CreateMap<ApiParameter, ApiParameter>();
		CreateMap<ApiParameterDto, ApiParameterImportDto>();
		CreateMap<ApiParameterTreeNodeDto, ApiParameterImportDto>();
		CreateMap<ApiParameterImportDto, ApiParameterTreeNodeDto>();
		CreateMap<ApiParameterImportDto, ApiParameterCreateDto>();
		CreateMap<ApiParameterImportDto, ApiParameterDto>();
		CreateMap<ApiParameterDto, ApiParameterUpdateDto>();
		CreateMap<ApiParameterDebugDto, ApiParameterDto>();
		CreateMap<ApiParameterDebugDto, ApiParameterImportDto>();
		CreateMap<ApiParameterDebugDto, ApiParameterTreeNodeDto>();
		CreateMap<ParameterAttribute, ParameterAttributeDto>();
		CreateMap<ParameterAttributeSaveDto, ParameterAttribute>();
		CreateMap<ParameterAttributeSaveDto, ParameterAttributeDto>();
		CreateMap<ParameterAttributeDto, ParameterAttributeImportDto>();
		CreateMap<ParameterAttributeDto, ParameterAttribute>();
		CreateMap<ParameterAttributeImportDto, ParameterAttribute>();
		CreateMap<ParameterAttributeImportDto, ParameterAttributeDto>();
	}
}
