using AutoMapper;
using CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;
using CMS.Unit.Debugs.Abstractions.Dtos.EventDebug;
using CMS.Unit.Debugs.Models.Entities;

namespace CMS.Unit.Debugs;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
		CreateMap<DataDebugDto, DataDebug>().ReverseMap();
		CreateMap<DataDebugCreateDto, DataDebug>().ReverseMap();
		CreateMap<EventDebugDto, EventDebug>().ReverseMap();
		CreateMap<EventDebugCreateDto, EventDebug>().ReverseMap();
		CreateMap<EventDebugItemDto, EventDebugItem>().ReverseMap();
	}
}
