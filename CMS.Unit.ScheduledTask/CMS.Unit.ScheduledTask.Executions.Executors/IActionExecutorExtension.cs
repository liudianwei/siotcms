using System.Collections.Generic;
using CMS.Unit.ScheduledTask.Abstractions;

namespace CMS.Unit.ScheduledTask.Executions.Executors;

public static class IActionExecutorExtension
{
	public static void AddChildren(this IActionExecutor executor, IActionExecutor child)
	{
		executor.Childrens.Add(child);
		child.Parent = executor;
	}

	public static List<IActionExecutor> GetChildrens(this IActionExecutor executor)
	{
		List<IActionExecutor> list = new List<IActionExecutor> { executor };
		executor.Childrens.ForEach((IActionExecutor e) =>
		{
			list.AddRange(e.GetChildrens());
		});
		return list;
	}

	public static List<ActionExecutorTrack> GetTracks(this IActionExecutor executor)
	{
		List<ActionExecutorTrack> tracks = executor.Tracks;
		if (executor.Childrens != null)
		{
			foreach (IActionExecutor children in executor.Childrens)
			{
				tracks.AddRange(children.GetTracks());
			}
		}
		return tracks;
	}
}
