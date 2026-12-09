using System.Threading.Tasks;
using CMS.Unit.Base.Core.Dto;

namespace CMS.Unit.Base.Core;

public interface IShiftService
{
	Task<ShiftConfig> GetShiftConfigAsync();

	Task<ShiftConfig> UpdateShiftConfigAsync(ShiftConfig config, bool isLog = true);
}
