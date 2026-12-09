using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS.ConfigDb;
using CMS.Unit.DeviceStats.Abstractions.Services;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Entities;
using CMS.Unit.DeviceStats.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.DeviceStats.Services;

public class DeviceStatsSettingService : IDeviceStatsSettingService
{
	private readonly ConfigDbContext _dbContext;

	private readonly IMapper _mapper;

	public DeviceStatsSettingService(ConfigDbContext dbContext, IMapper mapper)
	{
		_dbContext = dbContext;
		_mapper = mapper;
	}

	public async Task<DeviceStatsSettingDto> GetSettingAsync()
	{
		DeviceStatsSetting entity = await _dbContext.DeviceStatsSettings.OrderBy((DeviceStatsSetting a) => a.CreationTime).FirstOrDefaultAsync();
		if (entity == null)
		{
			entity = CreateDefault();
			await _dbContext.DeviceStatsSettings.AddAsync(entity);
			await _dbContext.SaveChangesAsync();
		}
		return _mapper.Map<DeviceStatsSettingDto>(entity);
	}

	public async Task<DeviceStatsSettingDto> SaveSettingAsync(DeviceStatsSettingDto dto)
	{
		DeviceStatsSetting entity = await _dbContext.DeviceStatsSettings.OrderBy((DeviceStatsSetting a) => a.CreationTime).FirstOrDefaultAsync();
		if (entity == null)
		{
			entity = CreateDefault();
			_mapper.Map(dto, entity);
			await _dbContext.DeviceStatsSettings.AddAsync(entity);
		}
		else
		{
			_mapper.Map(dto, entity);
			entity.State = true;
			entity.UpdateTime = DateTime.Now;
			_dbContext.DeviceStatsSettings.Update(entity);
		}
		await _dbContext.SaveChangesAsync();
		return _mapper.Map<DeviceStatsSettingDto>(entity);
	}

	private DeviceStatsSetting CreateDefault()
	{
		DateTime now = DateTime.Now;
		return new DeviceStatsSetting
		{
			Id = Guid.NewGuid(),
			State = true,
			Oee = true,
			RealTimeRange = "1",
			DataClear = "true",
			StateVariableType = StateVariableType.Boolean,
			CreationTime = now,
			UpdateTime = now
		};
	}
}
