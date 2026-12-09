using System.Threading.Tasks;

namespace CMS.Unit.ScheduledTask.Abstractions;

public interface IScheduledTaskPipelineService
{
	Task InitializeAsync();

	Task ClearAsync();
}
