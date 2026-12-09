using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;
using CMS.Unit.DeviceStats.Models.Dtos.Data;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IDataService
{
	Task SyncStructAsync();

	Task AddShutdownReasonFieldsAsync();

	Task UpdateMultiLanguageFieldsAsync();

	Task InsertPeriodBaseAsync(IDictionary<string, object?> data);

	Task InsertPeriodBaseAsync(List<string> columns, List<List<object?>> dataList);

	Task<int> UpdatePeriodBaseAsync(IDictionary<string, object?> data, string deviceName, string state, DateTime startTime);

	Task<int> UpdatePeriodBaseIsCurrentStateAsync();

	Task UpdatePeriodAggAsync(GroupIdentity groupIdentity, DateTime updateTime, List<DeviceTypeDto> deviceTypes);

	Task InsertOeeBaseAsync(IDictionary<string, object?> data);

	Task InsertOeeBaseAsync(List<string> columns, List<List<object?>> dataList);

	Task<IDictionary<string, decimal>> GetPeriodAsync(string deviceName, string? shift, DateTime? shiftDate);

	Task<IDictionary<string, decimal>> GetPeriodAsync(string deviceName, DateTime? shiftDate);

	Task<IDictionary<string, object?>> UpdateOeeShiftAsync(GroupIdentity groupIdentity, Planning planning, DateTime updateTime, List<DeviceTypeDto> deviceTypes);

	Task<IDictionary<string, object?>> UpdateOeeDateAsync(GroupIdentity groupIdentity, Planning planning, DateTime updateTime, List<DeviceTypeDto> deviceTypes);

	Task<IDictionary<string, object?>?> GetShiftOeeAsync(string deviceName, string? shift, DateTime? shiftDate);

	Task<IDictionary<string, object?>?> GetDateOeeAsync(string deviceName, DateTime? shiftDate);

	Task<int> UpdateReasonAsync(StateUpdateReasonDto dto);

	Task<int> UpdateReasonAsync(string oldType, string oldReason, string newType, string newReason);

	Task<IEnumerable<IDictionary<string, object?>>> GetPendingAsync();

	Task<IEnumerable<StateReasonStatsDto>> GetRecentStatsAsync(string state);
}
