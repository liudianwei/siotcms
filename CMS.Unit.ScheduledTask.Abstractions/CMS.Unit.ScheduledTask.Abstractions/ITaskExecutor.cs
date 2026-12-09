using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Unit.ScheduledTask.Abstractions;

public interface ITaskExecutor
{
	List<ActionExecutorTrack> Tracks { get; }

	Task ExecuteAsync(Guid taskId, string actionDsl);
}
