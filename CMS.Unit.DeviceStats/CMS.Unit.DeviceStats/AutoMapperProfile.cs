using System;
using System.Collections.Generic;
using AutoMapper;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Entities;

namespace CMS.Unit.DeviceStats;

public class AutoMapperProfile : Profile
{
	public AutoMapperProfile()
	{
		CreateMap<DeviceStatsSetting, DeviceStatsSettingDto>();
		CreateMap<DeviceStatsSettingDto, DeviceStatsSetting>();
		CreateMap<DeviceState, DeviceStateDto>();
		CreateMap<DeviceStateDto, DeviceState>().ForMember((DeviceState x) => x.Systematic, (IMemberConfigurationExpression<DeviceStateDto, DeviceState, bool> opt) =>
		{
			opt.Ignore();
		}).ForMember((DeviceState x) => x.SystemName, (IMemberConfigurationExpression<DeviceStateDto, DeviceState, string> opt) =>
		{
			opt.Ignore();
		});
		CreateMap<DeviceType, DeviceTypeDto>();
		CreateMap<DeviceTypeDto, DeviceType>();
		CreateMap<DeviceTypeItem, DeviceTypeItemDto>();
		CreateMap<DeviceTypeItemDto, DeviceTypeItem>();
		CreateMap<DeviceStatsInfo, DeviceStatsInfoDto>().ForMember((DeviceStatsInfoDto x) => x.TypeItems, (IMemberConfigurationExpression<DeviceStatsInfo, DeviceStatsInfoDto, IDictionary<string, string>> opt) =>
		{
			opt.Ignore();
		}).ForMember((DeviceStatsInfoDto x) => x.States, (IMemberConfigurationExpression<DeviceStatsInfo, DeviceStatsInfoDto, IDictionary<string, string>> opt) =>
		{
			opt.Ignore();
		}).ForMember((DeviceStatsInfoDto x) => x.StatePeriods, (IMemberConfigurationExpression<DeviceStatsInfo, DeviceStatsInfoDto, IDictionary<string, string>> opt) =>
		{
			opt.Ignore();
		});
		CreateMap<DeviceStatsInfoDto, DeviceStatsInfo>().ForMember((DeviceStatsInfo x) => x.Id, (IMemberConfigurationExpression<DeviceStatsInfoDto, DeviceStatsInfo, Guid> opt) =>
		{
			opt.Ignore();
		}).ForMember((DeviceStatsInfo x) => x.TypeItems, (IMemberConfigurationExpression<DeviceStatsInfoDto, DeviceStatsInfo, string> opt) =>
		{
			opt.Ignore();
		}).ForMember((DeviceStatsInfo x) => x.States, (IMemberConfigurationExpression<DeviceStatsInfoDto, DeviceStatsInfo, string> opt) =>
		{
			opt.Ignore();
		})
			.ForMember((DeviceStatsInfo x) => x.StatePeriods, (IMemberConfigurationExpression<DeviceStatsInfoDto, DeviceStatsInfo, string> opt) =>
			{
				opt.Ignore();
			});
		CreateMap<StateType, StateTypeDto>();
		CreateMap<StateTypeDto, StateType>();
		CreateMap<StateReason, StateReasonDto>();
		CreateMap<StateReasonDto, StateReason>();
	}
}
