using System;

namespace CMS.Project.Abstractions;

public interface IProjectServiceValidator
{
	(bool Pass, string? Message) VerifyService(IServiceProvider serviceProvider, IProjectService service);
}
