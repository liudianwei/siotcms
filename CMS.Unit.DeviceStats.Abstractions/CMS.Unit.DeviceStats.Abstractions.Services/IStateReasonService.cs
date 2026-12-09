using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.DeviceStats.Models.Dtos;

namespace CMS.Unit.DeviceStats.Abstractions.Services;

public interface IStateReasonService
{
	Task<IEnumerable<StateReasonDto>> GetAllAsync();

	Task<IEnumerable<StateReasonDto>> SaveAllAsync(IEnumerable<StateReasonDto> dtos);

	Task<StateReasonDto> CreateAsync(StateReasonDto dto);

	Task<IEnumerable<StateReasonDto>> AdjustAsync(StateReasonAdjustDto dto);

	Task<Stream> ExportAsync();

	Task<IEnumerable<StateReasonDto>> ImportAsync(Stream stream);
}
