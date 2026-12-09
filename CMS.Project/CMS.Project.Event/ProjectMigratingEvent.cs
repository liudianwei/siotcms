using MediatR;

namespace CMS.Project.Event;

public class ProjectMigratingEvent : INotification
{
	public ProjectInfo OriginInfo { get; set; }

	public ProjectMigratingEvent(ProjectInfo originInfo)
	{
		OriginInfo = originInfo;
	}
}
