using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Alarm.Models;

namespace CMS.Unit.Alarm.Abstractions.Repository;

public interface IAlarmSaveFrequencyConfigRepository : IRepository<AlarmSaveFrequencyConfig>
{
	Task<AlarmSaveFrequencyConfig> GetConfigAsync();
}
