using System.Threading.Tasks;

namespace CMS.Unit.Alarm.Abstractions.Services;

public interface IAlarmTableService
{
	Task MigrationAlarmTable();
}
