using System;
using System.Threading.Tasks;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Alarm;

public class AlarmConfigService : IAlarmConfigService
{
	private readonly IAlarmSaveFrequencyConfigRepository _repository;

	public AlarmConfigService(IAlarmSaveFrequencyConfigRepository repository)
	{
		_repository = repository;
	}

	public async Task<AlarmConfigDTO> GetConfigAsync()
	{
		AlarmSaveFrequencyConfig alarmSaveFrequencyConfig = await _repository.AsQueryable().FirstOrDefaultAsync();
		if (alarmSaveFrequencyConfig == null)
		{
			alarmSaveFrequencyConfig = Create();
		}
		return ToDto(alarmSaveFrequencyConfig);
	}

	public async Task<AlarmConfigDTO> UpdateConfigAsync(AlarmConfigDTO dto)
	{
		if (dto.Frequency <= 0 || dto.Frequency > 60)
		{
			throw new ArgumentException($"错误的保存频率值{dto.Frequency}，应设置大于零且小于等于60的整数");
		}
		if (dto.DurationMinuteDecimals < 0 || dto.DurationMinuteDecimals > 4)
		{
			throw new ArgumentException($"错误的持续时间（m）小数位数{dto.DurationMinuteDecimals}，应设置大于等于零且小于等于4的整数");
		}
		if (dto.DurationHourDecimals < 0 || dto.DurationHourDecimals > 4)
		{
			throw new ArgumentException($"错误的持续时间（h）小数位数{dto.DurationHourDecimals}，应设置大于等于零且小于等于4的整数");
		}
		AlarmSaveFrequencyConfig entity = await _repository.AsQueryable().FirstOrDefaultAsync();
		if (entity == null)
		{
			entity = Create();
		}
		entity.Frequency = dto.Frequency;
		entity.DurationMinuteDecimals = dto.DurationMinuteDecimals;
		entity.DurationHourDecimals = dto.DurationHourDecimals;
		await _repository.UpdateAsync(entity);
		return ToDto(entity);
	}

	private AlarmSaveFrequencyConfig Create()
	{
		AlarmSaveFrequencyConfig alarmSaveFrequencyConfig = new AlarmSaveFrequencyConfig();
		_repository.Add(alarmSaveFrequencyConfig);
		return alarmSaveFrequencyConfig;
	}

	private AlarmConfigDTO ToDto(AlarmSaveFrequencyConfig entity)
	{
		return new AlarmConfigDTO
		{
			Frequency = entity.Frequency,
			DurationMinuteDecimals = entity.DurationMinuteDecimals,
			DurationHourDecimals = entity.DurationHourDecimals
		};
	}
}
