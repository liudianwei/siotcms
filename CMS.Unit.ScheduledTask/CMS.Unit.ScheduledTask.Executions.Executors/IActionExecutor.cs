using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Executions.Models;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public interface IActionExecutor
{
	List<ActionExecutorTrack> Tracks { get; }

	List<IActionExecutor> Childrens { get; set; }

	IActionExecutor? Parent { get; set; }

	Task ExecuteAsync(Node node);
}
