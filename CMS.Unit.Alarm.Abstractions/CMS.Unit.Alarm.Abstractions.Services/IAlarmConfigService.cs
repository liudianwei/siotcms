using System.Threading.Tasks;
using CMS.Unit.Alarm.DTO;

namespace CMS.Unit.Alarm.Abstractions.Services;

public interface IAlarmConfigService
{
	Task<AlarmConfigDTO> GetConfigAsync();

	Task<AlarmConfigDTO> UpdateConfigAsync(AlarmConfigDTO dto);
}
