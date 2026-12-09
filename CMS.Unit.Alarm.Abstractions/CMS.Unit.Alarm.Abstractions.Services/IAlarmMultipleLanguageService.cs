using System.Threading.Tasks;

namespace CMS.Unit.Alarm.Abstractions.Services;

public interface IAlarmMultipleLanguageService
{
	Task SyncOriginalsAsync();

	Task InitializeAsync();
}
